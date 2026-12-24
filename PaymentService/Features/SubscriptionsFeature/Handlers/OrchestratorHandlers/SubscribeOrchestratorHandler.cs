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
        private const int MaxAttempts = 3;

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
            // Cheap validations first: no SQL, no mutation
            if (string.IsNullOrWhiteSpace(r.IdempotencyKey) || r.IdempotencyKey.Length > 100)
                return RequestResponse<SubscriptionResultDto>.Fail("A valid idempotency key (max 100 chars) is required.", 400);

            if (r.PlanId == Guid.Empty)
                return RequestResponse<SubscriptionResultDto>.Fail("PlanId is required.", 400);

            if (!MockPaymentProvider.TryCharge(r.SimulateResult, out var result))
                return RequestResponse<SubscriptionResultDto>.Fail("Unsupported mock payment result.", 400);

            // 1) Idempotent replay: same key => same receipt, no new charge (AC01)
            var replay = await TryReplayAsync(r, ct);
            if (replay is not null) return replay;

            // 2) The plan must exist, be active and be Premium
            var planRes = await _mediator.Send(new GetPlanByIdQuery(r.PlanId), ct);
            if (!planRes.Success) return RequestResponse<SubscriptionResultDto>.Fail(planRes.Message, planRes.StatusCode);
            if (planRes.Data is null) return RequestResponse<SubscriptionResultDto>.Fail("Plan not found.", 404);
            if (planRes.Data.Tier == AccessTier.Free)
                return RequestResponse<SubscriptionResultDto>.Fail("The Free plan needs no payment.", 400);

            var plan = planRes.Data;
            var paymentId = Guid.Empty;

            // 3) One transaction: payment + (if it succeeded) subscription. All or nothing.
            // If a concurrent request changed the same data, the whole transaction was rolled back,
            // so we simply run it again (bounded) and it re-reads the latest state.
            for (var attempt = 1; ; attempt++)
            {
                paymentId = Guid.Empty;
                var now = _time.GetUtcNow().UtcDateTime;

                try
                {
                    await _uow.ExecuteAsync(async () =>
                    {
                        var created = await _mediator.Send(
                            new CreatePaymentCommand(r.UserId, plan.Id, plan.Price, r.IdempotencyKey), ct);
                        if (!created.Success)
                            throw new PaymentFlowException(created.Message, created.StatusCode);
                        paymentId = created.Data;

                        // AC02: only an approved payment can activate or extend.
                        // The activation runs BEFORE completing the payment so we know the granted period.
                        DateTime? grantedStart = null, grantedEnd = null;
                        if (result == PaymentStatus.Succeeded)
                        {
                            var activated = await _mediator.Send(
                                new ActivateOrExtendSubscriptionCommand(r.UserId, plan.Id, plan.DurationMonths, now), ct);
                            if (!activated.Success)
                                throw new PaymentFlowException(activated.Message, activated.StatusCode);
                            grantedStart = activated.Data!.StartsAtUtc;
                            grantedEnd = activated.Data.ExpiresAtUtc;
                        }

                        // The payment stores its own receipt (period) in the same transaction
                        var completed = await _mediator.Send(
                            new CompletePaymentCommand(paymentId, result, now, grantedStart, grantedEnd), ct);
                        if (!completed.Success)
                            throw new PaymentFlowException(completed.Message, completed.StatusCode);
                    }, ct);

                    break; // committed
                }
                catch (PaymentFlowException ex)
                {
                    // The UnitOfWork already rolled back; map the original failure outside the transaction
                    return RequestResponse<SubscriptionResultDto>.Fail(ex.Message, ex.StatusCode);
                }
                catch (DbUpdateConcurrencyException)
                {
                    // Someone changed the same subscription row first (e.g. another renewal)
                    if (attempt < MaxAttempts) continue;
                    return RequestResponse<SubscriptionResultDto>.Fail(
                        "The subscription was changed by another request. Please retry.", 409);
                }
                catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
                {
                    // (a) the same key was sent twice at the same time: the winner exists, replay its receipt
                    var winner = await TryReplayAsync(r, ct);
                    if (winner is not null) return winner;

                    // (b) another request created this user's Active row first: retry, it will now extend it
                    if (attempt < MaxAttempts) continue;
                    return RequestResponse<SubscriptionResultDto>.Fail(
                        "Another subscription operation is in progress. Please retry.", 409);
                }
            }

            return await BuildResultAsync(paymentId, ct);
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

            // The key belongs to the original request: a different plan is a conflicting request
            if (existing.Data.PlanId != r.PlanId)
                return RequestResponse<SubscriptionResultDto>.Fail(
                    "Idempotency key was used with a different plan.", 409);

            return await BuildResultAsync(existing.Data.Id, ct);
        }

        // The receipt comes ONLY from the payment row (saved at payment time), never from the live subscription
        private async Task<RequestResponse<SubscriptionResultDto>> BuildResultAsync(
            Guid paymentId, CancellationToken ct)
        {
            var pay = await _mediator.Send(new GetPaymentByIdQuery(paymentId), ct);
            if (!pay.Success || pay.Data is null)
                return RequestResponse<SubscriptionResultDto>.Fail("Payment not found.", 404);

            return RequestResponse<SubscriptionResultDto>.Ok(new SubscriptionResultDto
            {
                PaymentId = pay.Data.Id,
                PaymentStatus = pay.Data.Status,
                Amount = pay.Data.Amount,
                SubscriptionStartsAtUtc = pay.Data.GrantedStartsAtUtc,
                SubscriptionExpiresAtUtc = pay.Data.GrantedExpiresAtUtc
            });
        }
    }
}