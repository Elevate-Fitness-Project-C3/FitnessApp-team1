using MediatR;
using PaymentService.Features.SubscriptionsFeature.Helpers;
using PaymentService.Features.SubscriptionsFeature.Queries;
using PaymentService.Features.SubscriptionsFeature.ViewModels;
using PaymentService.Mapping;
using PaymentService.Shared;
using System.Security.Claims;

namespace PaymentService.Features.SubscriptionsFeature.EndPoints
{
    public static class GetMySubscriptionsEndpoint
    {
        public static void MapGetMySubscriptions(this IEndpointRouteBuilder app)
        {
            app.MapGet("/api/payment/subscriptions/me", async (
                ClaimsPrincipal user,
                IMediator mediator,
                CancellationToken ct,
                int? page,
                int? pageSize) =>
            {
                if (!Guid.TryParse(user.FindFirstValue("sub"), out var userId))
                    return Results.Json(
                        EndpointResponse<PagedResultViewModel<MySubscriptionViewModel>>.Fail("Unauthorized", 401),
                        statusCode: 401);

                var currentPage = page ?? 1;
                var currentPageSize = pageSize ?? SubscriptionPaging.DefaultPageSize;

                if (currentPage < 1 || currentPage > SubscriptionPaging.MaxPage ||
                    currentPageSize < 1 || currentPageSize > SubscriptionPaging.MaxPageSize)
                    return Results.Json(
                        EndpointResponse<PagedResultViewModel<MySubscriptionViewModel>>.Fail(
                            $"page must be between 1 and {SubscriptionPaging.MaxPage}, " +
                            $"and pageSize between 1 and {SubscriptionPaging.MaxPageSize}.", 400),
                        statusCode: 400);

                var result = await mediator.Send(
                    new GetMySubscriptionsQuery(userId, currentPage, currentPageSize), ct);

                var mapped = result.Success && result.Data is not null
                    ? RequestResponse<PagedResultViewModel<MySubscriptionViewModel>>.Ok(result.Data.ToViewModel())
                    : RequestResponse<PagedResultViewModel<MySubscriptionViewModel>>.Fail(
                        result.Message, result.StatusCode, result.Errors);

                return Results.Json(
                    EndpointResponse<PagedResultViewModel<MySubscriptionViewModel>>.FromResult(mapped),
                    statusCode: mapped.StatusCode);
            })
            .RequireAuthorization();
        }
    }
}