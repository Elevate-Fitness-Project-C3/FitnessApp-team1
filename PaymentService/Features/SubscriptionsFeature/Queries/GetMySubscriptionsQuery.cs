using MediatR;
using PaymentService.Features.SubscriptionsFeature.DTOs;
using PaymentService.Shared;

namespace PaymentService.Features.SubscriptionsFeature.Queries
{
    public record GetMySubscriptionsQuery(Guid UserId)
        : IRequest<RequestResponse<List<MySubscriptionDto>>>;
}
