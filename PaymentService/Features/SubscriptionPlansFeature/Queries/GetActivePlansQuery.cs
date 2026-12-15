using MediatR;
using PaymentService.Features.SubscriptionPlansFeature.DTOs;
using PaymentService.Shared;

namespace PaymentService.Features.SubscriptionPlansFeature.Queries
{
    public record GetActivePlansQuery : IRequest<RequestResponse<List<SubscriptionPlanDto>>>;
}
