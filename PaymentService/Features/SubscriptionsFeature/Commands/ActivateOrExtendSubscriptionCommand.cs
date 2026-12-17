using MediatR;

namespace PaymentService.Features.SubscriptionsFeature.Commands
{
    public record ActivateOrExtendSubscriptionCommand(Guid UserId, Guid PlanId, int DurationMonths, DateTime NowUtc) : IRequest;
}
