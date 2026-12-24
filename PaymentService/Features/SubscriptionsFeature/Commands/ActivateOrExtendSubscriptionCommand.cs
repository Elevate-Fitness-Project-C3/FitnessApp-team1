using MediatR;
using PaymentService.Features.SubscriptionsFeature.DTOs;
using PaymentService.Shared;

namespace PaymentService.Features.SubscriptionsFeature.Commands
{
    public record ActivateOrExtendSubscriptionCommand(Guid UserId, Guid PlanId, int DurationMonths, DateTime NowUtc)
        : IRequest<RequestResponse<SubscriptionPeriodDto>>;
}
