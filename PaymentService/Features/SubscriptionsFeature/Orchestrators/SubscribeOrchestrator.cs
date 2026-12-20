using MediatR;
using PaymentService.Features.SubscriptionsFeature.DTOs;
using PaymentService.Shared;

namespace PaymentService.Features.SubscriptionsFeature.Orchestrators
{
    public record SubscribeOrchestrator(Guid UserId, Guid PlanId, string IdempotencyKey, string? SimulateResult)
        : IRequest<RequestResponse<SubscriptionResultDto>>;
}
