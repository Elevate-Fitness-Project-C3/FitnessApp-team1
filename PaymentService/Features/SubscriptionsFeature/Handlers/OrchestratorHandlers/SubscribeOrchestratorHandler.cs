using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.Enums;
using PaymentService.Domain.IRepositories;
using PaymentService.Features.SubscriptionsFeature.Commands;
using PaymentService.Features.SubscriptionsFeature.DTOs;
using PaymentService.Features.SubscriptionsFeature.Helpers;
using PaymentService.Features.SubscriptionsFeature.Orchestrators;
using PaymentService.Features.SubscriptionsFeature.Queries;
using PaymentService.Shared;

namespace PaymentService.Features.SubscriptionsFeature.Handlers.OrchestratorHandlers
{
    public class SubscribeOrchestratorHandler
        : IRequestHandler<SubscribeOrchestrator, RequestResponse<SubscriptionResultDto>>
    {
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _uow;
        private readonly TimeProvider _time;

        public SubscribeOrchestratorHandler(IMediator mediator, IUnitOfWork uow, TimeProvider time)
        {
            _mediator = mediator;
            _uow = uow;
            _time = time;
        }

        public async Task<RequestResponse<SubscriptionResultDto>> Handle(
            SubscribeOrchestrator r, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(r.IdempotencyKey) || r.IdempotencyKey.Length > 100)
                return RequestResponse<SubscriptionResultDto>.Fail("A valid idempotency key (max 100 chars) is required.", 400);

            // 1) Idempotent replay: same key => same result, no new charge (AC01)
            var replay = await TryReplayAsync(r, ct);
            if (replay is not null) return replay;

            // 2) The plan must exist, be active and be Premium
            var planRes = await _mediator.Send(new GetPlanByIdQuery(r.PlanId), ct);
            if (!planRes.Success) return RequestResponse<SubscriptionResultDto>.Fail(planRes.Message, planRes.StatusCode);
            if (planRes.Data is null) return RequestResponse<SubscriptionResultDto>.Fail("Plan not found.", 404);
            if (planRes.Data.Tier == AccessTier.Free)
                return RequestResponse<SubscriptionResultDto>.Fail("The Free plan needs no payment.", 400);

            var plan = planRes.Data;
            var now = _time.GetUtcNow().UtcDateTime;
            var result = MockPaymentProvider.Charge(r.SimulateResult);
            var paymentId = Guid.Empty;

            // 3) One transaction: payment + (if it succeeded) subscription. All or nothing.
            try
            {
                await _uow.ExecuteAsync(async () =>
                {
                    paymentId = await _mediator.Send(
                        new CreatePaymentCommand(r.UserId, plan.Id, plan.Price, r.IdempotencyKey), ct);

                    await _mediator.Send(new CompletePaymentCommand(paymentId, result, now), ct);

                    // AC02: only an approved payment can activate or extend
                    if (result == PaymentStatus.Succeeded)
                        await _mediator.Send(
                            new ActivateOrExtendSubscriptionCommand(r.UserId, plan.Id, plan.DurationMonths, now), ct);
                }, ct);
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                // Two requests with the same key raced; the loser rolled back.
                // Re-read: the winner's payment now exists, so replay it.
                var raced = await TryReplayAsync(r, ct);
                if (raced is not null) return raced;
                throw; // a different unique violation: let it surface
            }

            return await BuildResultAsync(r.UserId, paymentId, ct);
        }

        private async Task<RequestResponse<SubscriptionResultDto>?> TryReplayAsync(SubscribeOrchestrator r, CancellationToken ct)
        {
            var existing = await _mediator.Send(new GetPaymentByIdempotencyKeyQuery(r.IdempotencyKey), ct);
            if (!existing.Success)
                return RequestResponse<SubscriptionResultDto>.Fail(existing.Message, existing.StatusCode);
            if (existing.Data is null) return null;

            // Security: the key is unique across ALL users. Never return another user's payment.
            if (existing.Data.UserId != r.UserId)
                return RequestResponse<SubscriptionResultDto>.Fail("Idempotency key already used.", 409);

            return await BuildResultAsync(r.UserId, existing.Data.Id, ct);
        }

        private async Task<RequestResponse<SubscriptionResultDto>> BuildResultAsync(
            Guid userId, Guid paymentId, CancellationToken ct)
        {
            var mine = await _mediator.Send(new GetMySubscriptionsQuery(userId), ct);
            if (!mine.Success) return RequestResponse<SubscriptionResultDto>.Fail(mine.Message, mine.StatusCode);

            var pay = await _mediator.Send(new GetPaymentByIdQuery(paymentId), ct);
            if (!pay.Success || pay.Data is null)
                return RequestResponse<SubscriptionResultDto>.Fail("Payment not found.", 404);

            var active = mine.Data!.FirstOrDefault(s => s.Status == nameof(SubscriptionStatus.Active));

            return RequestResponse<SubscriptionResultDto>.Ok(new SubscriptionResultDto
            {
                PaymentId = pay.Data.Id,
                PaymentStatus = pay.Data.Status,
                Amount = pay.Data.Amount,
                SubscriptionStartsAtUtc = pay.Data.Status == PaymentStatus.Succeeded ? active?.StartsAtUtc : null,
                SubscriptionExpiresAtUtc = pay.Data.Status == PaymentStatus.Succeeded ? active?.ExpiresAtUtc : null
            });
        }
    }
}

