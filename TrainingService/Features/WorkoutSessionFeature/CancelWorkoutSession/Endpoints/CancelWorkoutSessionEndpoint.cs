using FitnessApp.Auth;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TrainingService.Features.Shared;
using TrainingService.Features.WorkoutSessionFeature.CancelWorkoutSession.Orchestrators;

namespace TrainingService.Features.WorkoutSessionFeature.CancelWorkoutSession.Endpoints
{
    public static class CancelWorkoutSessionEndpoint
    {
        public static void MapCancelWorkoutSessionEndpoint(
    this IEndpointRouteBuilder app)
        {
            app.MapPost("/api/workout-sessions/cancel", async (
                [FromServices] IMediator mediator,
                Guid WorkoutSessionId,
                ICurrentUser currentUser,
                CancellationToken ct) =>
            {
                var result = await mediator.Send(new CancelWorkoutSessionOrchestrator (currentUser.UserId, WorkoutSessionId), ct);
                var response = EndpointResponse<Guid>.FromResult(result);

                return Results.Json(response, statusCode: result.StatusCode);
            })
            .WithName("CancelWorkoutSession")
            .WithTags("WorkoutSessions")
            .RequireAuthorization();
        }
    }
}
