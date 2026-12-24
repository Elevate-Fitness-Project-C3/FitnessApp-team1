using MediatR;
using PaymentService.Features.SubscriptionsFeature.DTOs;
using PaymentService.Shared;

namespace PaymentService.Features.SubscriptionsFeature.Queries
{
    public record GetPlanByIdQuery(Guid PlanId) : IRequest<RequestResponse<PlanForPaymentDto?>>;
}
