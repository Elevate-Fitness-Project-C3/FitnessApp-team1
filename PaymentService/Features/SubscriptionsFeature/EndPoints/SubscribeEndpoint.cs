using MediatR;
using PaymentService.Features.SubscriptionsFeature.Orchestrators;
using PaymentService.Features.SubscriptionsFeature.ViewModels;
using PaymentService.Mapping;
using PaymentService.Shared;
using System.Security.Claims;

namespace PaymentService.Features.SubscriptionsFeature.EndPoints
{
    public static class SubscribeEndpoint
    {
        public static void MapSubscribe(this IEndpointRouteBuilder app)
        {
            app.MapPost("/api/payment/subscriptions", async (
                SubscribeRequestViewModel body,
                ClaimsPrincipal user,
                IMediator mediator,
                IWebHostEnvironment env,
                CancellationToken ct) =>
            {
                if (!Guid.TryParse(user.FindFirstValue("sub"), out var userId))
                    return Results.Json(EndpointResponse<SubscriptionResultViewModel>.Fail("Unauthorized", 401), statusCode: 401);

                // The simulate switch is honoured in Development only
                if (!env.IsDevelopment() && body.SimulateResult is not null)
                    return Results.Json(EndpointResponse<SubscriptionResultViewModel>.Fail("simulateResult is not allowed.", 400), statusCode: 400);
                var result = await mediator.Send(
                    new SubscribeOrchestrator(userId, body.PlanId, body.IdempotencyKey, body.SimulateResult), ct);

                var mapped = result.Success && result.Data is not null
                    ? RequestResponse<SubscriptionResultViewModel>.Ok(result.Data.ToViewModel())
                    : RequestResponse<SubscriptionResultViewModel>.Fail(result.Message, result.StatusCode, result.Errors);

                return Results.Json(EndpointResponse<SubscriptionResultViewModel>.FromResult(mapped),
                                    statusCode: mapped.StatusCode);
            })
            .RequireAuthorization();
        }
    }
}
