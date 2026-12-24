using MediatR;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Enums;
using PaymentService.Domain.IRepositories;
using PaymentService.Features.SubscriptionsFeature.Commands;
using PaymentService.Shared;

namespace PaymentService.Features.SubscriptionsFeature.Handlers.CommandHandlers
{
    public class CompletePaymentCommandHandler : IRequestHandler<CompletePaymentCommand, RequestResponse>
    {
        private readonly IGenericRepository<PaymentTransaction> _repo;
        public CompletePaymentCommandHandler(IGenericRepository<PaymentTransaction> repo) => _repo = repo;

        public async Task<RequestResponse> Handle(CompletePaymentCommand request, CancellationToken cancellationToken)
        {
            //1. Validate the request: only Succeeded / Failed are supported final states
            if (request.Result is not (PaymentStatus.Succeeded or PaymentStatus.Failed))
                return RequestResponse.Fail("A payment can only be completed as Succeeded or Failed.", 400);

            // A succeeded payment must carry the period it granted (it becomes the stable receipt)
            if (request.Result == PaymentStatus.Succeeded &&
                (request.GrantedStartsAtUtc is null || request.GrantedExpiresAtUtc is null))
                return RequestResponse.Fail("A succeeded payment must carry the granted period.", 400);

            //2. Load the payment (it is already tracked in this transaction)
            var payment = await _repo.GetByIdAsync(request.PaymentId, cancellationToken);
            if (payment is null)
                return RequestResponse.Fail($"Payment {request.PaymentId} not found.", 404);

            //3. A payment can be completed only once
            if (payment.Status != PaymentStatus.Pending)
                return RequestResponse.Fail($"Payment {request.PaymentId} is already completed.", 409);

            //4. Final state
            payment.Status = request.Result;

            if (request.Result == PaymentStatus.Succeeded)
            {
                payment.PaidAtUtc = request.NowUtc;
                // The receipt: saved once, never recalculated from the live subscription
                payment.GrantedStartsAtUtc = request.GrantedStartsAtUtc;
                payment.GrantedExpiresAtUtc = request.GrantedExpiresAtUtc;
            }
            else
            {
                payment.PaidAtUtc = null;
                payment.GrantedStartsAtUtc = null;
                payment.GrantedExpiresAtUtc = null;
            }

            return RequestResponse.Ok();
        }
    }
}