using MediatR;
using PaymentService.Features.SubscriptionsFeature.DTOs;
using PaymentService.Shared;

namespace PaymentService.Features.SubscriptionsFeature.Queries
{
    public record GetMySubscriptionsQuery(Guid UserId, int Page, int PageSize)
        : IRequest<RequestResponse<PagedResultDto<MySubscriptionDto>>>;
}
