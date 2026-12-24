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
            //1. Validate the request
            if (request.Result is not (PaymentStatus.Succeeded or PaymentStatus.Failed))
                return RequestResponse.Fail("A payment can only be completed as Succeeded or Failed.", 400);

            //2. Load the payment from the database
            var payment = await _repo.GetByIdAsync(request.PaymentId, cancellationToken)
                ?? throw new InvalidOperationException($"Payment {request.PaymentId} not found.");

            //3. Check if the payment is already completed
            if (payment.Status != PaymentStatus.Pending)
                throw new InvalidOperationException($"Payment {request.PaymentId} is already completed.");

            //4. Update the payment status and paid date
            payment.Status = request.Result;
            //5. If the payment succeeded, set the paid date to now
            payment.PaidAtUtc = request.Result == PaymentStatus.Succeeded ? request.NowUtc : null;

            return RequestResponse.Ok();
        }
    }
}
