using MediatR;

namespace PaymentService.Features.SubscriptionsFeature.Commands
{
    public record CreatePaymentCommand(Guid UserId, Guid PlanId, decimal Amount, string IdempotencyKey) : IRequest<Guid>;
}
