using MediatR;
using PaymentService.Shared;

namespace PaymentService.Features.SubscriptionsFeature.Commands
{
    public record CreatePaymentCommand(Guid UserId, Guid PlanId, decimal Amount, string IdempotencyKey) : IRequest<RequestResponse<Guid>>;
}
