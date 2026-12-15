using MediatR;
using PaymentService.Features.SubscriptionPlansFeature.Queries;
using PaymentService.Features.SubscriptionPlansFeature.ViewModels;
using PaymentService.Mapping;
using PaymentService.Shared;

namespace PaymentService.Features.SubscriptionPlansFeature.EndPoints
{
    public static class GetActivePlansEndpoint
    {
        public static void MapGetActivePlans(this IEndpointRouteBuilder app)
        {
            app.MapGet("/api/payment/plans", async (IMediator _mediator, CancellationToken ct) => 
            {
                var result = await _mediator.Send(new GetActivePlansQuery(), ct);

                var mapped = result.Success && result.Data is not null
                ? RequestResponse<List<SubscriptionPlanViewModel>>.Ok(result.Data.Select(d => d.ToViewModel()).ToList())
                : RequestResponse<List<SubscriptionPlanViewModel>>.Fail(result.Message, result.StatusCode, result.Errors);

                return Results.Json(EndpointResponse<List<SubscriptionPlanViewModel>>.FromResult(mapped),statusCode: mapped.StatusCode);
            })
            .RequireAuthorization();
        }
    }
}
