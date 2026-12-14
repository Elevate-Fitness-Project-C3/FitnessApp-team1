using FitnessApp.Auth;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TrainingService.Features.SessionExerciseFeature.DTOs.RecordSkippedExercises;
using TrainingService.Features.SessionExerciseFeature.RecordSkippedExercises.Orchestrator;
using TrainingService.Features.SessionExerciseFeature.ViewModels;
using TrainingService.Features.Shared;

namespace TrainingService.Features.SessionExerciseFeature.RecordSkippedExercises.Endpoints
{
    public static class RecordSkippedExerciseEndpoint
    {
        public static void MapRecordSkippedExerciseEndpoint(
    this IEndpointRouteBuilder app)
        {
            app.MapPost("/api/workout-sessions/exercises/skipped", async (
                [FromServices] IMediator mediator,
                [FromBody] RecordSkippedExerciseRequestViewModel body,
                ICurrentUser currentUser,
                CancellationToken ct) =>
            {
                var result = await mediator.Send(
                    new RecordSkippedExerciseOrchestrator(
                        currentUser.UserId,
                        body.WorkoutSessionId,
                        body.WorkoutExerciseId
                        ),
                    ct);
                var response = EndpointResponse<RecordSkippedExerciseDto>.FromResult(result);

                return Results.Json(response, statusCode: result.StatusCode);
            })
            .WithName("RecordSkippedExercise")
            .WithTags("WorkoutSessions")
            .RequireAuthorization();
        }
    }
}
