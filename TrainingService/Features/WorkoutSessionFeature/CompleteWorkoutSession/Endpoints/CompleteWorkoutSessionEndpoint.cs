using MediatR;
using Microsoft.AspNetCore.Mvc;
using TrainingService.Features.Shared;
using TrainingService.Features.WorkoutSessionFeature.CompleteWorkoutSession.Orchestrators;

namespace TrainingService.Features.WorkoutSessionFeature.CompleteWorkoutSession.Endpoints
{
    public static class CompleteWorkoutSessionEndpoint
    {
        public static void MapCompleteWorkoutSessionEndpoint(
    this IEndpointRouteBuilder app)
        {
            app.MapPost("/api/workout-sessions/complete", async (
                [FromServices] IMediator mediator,
                [FromBody] CompleteWorkoutSessionOrchestrator request,
                CancellationToken ct) =>
            {
                var result = await mediator.Send(request, ct);
                var response = EndpointResponse<Guid>.FromResult(result);

                return Results.Json(response, statusCode: result.StatusCode);
            })
            .WithName("CompleteWorkoutSession")
            .WithTags("WorkoutSessions")
            .RequireAuthorization();
        }
    }
}
