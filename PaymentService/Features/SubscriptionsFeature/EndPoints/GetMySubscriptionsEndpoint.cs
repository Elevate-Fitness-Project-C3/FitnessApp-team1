using MediatR;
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
            app.MapGet("/api/payment/subscriptions/me", async (ClaimsPrincipal user, IMediator mediator, CancellationToken ct) =>
            {
                if (!Guid.TryParse(user.FindFirstValue("sub"), out var userId))
                    return Results.Json(EndpointResponse<List<MySubscriptionViewModel>>.Fail("Unauthorized", 401), statusCode: 401);

                var result = await mediator.Send(new GetMySubscriptionsQuery(userId), ct);

                var mapped = result.Success && result.Data is not null
                    ? RequestResponse<List<MySubscriptionViewModel>>.Ok(result.Data.Select(d => d.ToViewModel()).ToList())
                    : RequestResponse<List<MySubscriptionViewModel>>.Fail(result.Message, result.StatusCode, result.Errors);

                return Results.Json(EndpointResponse<List<MySubscriptionViewModel>>.FromResult(mapped),statusCode: mapped.StatusCode);
            })
            .RequireAuthorization();
        }
    }
    
}
