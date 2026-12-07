using MediatR;
using Microsoft.AspNetCore.Mvc;
using TrainingService.Features.SessionExerciseFeature.DTOs.RecordPerformedExercises;
using TrainingService.Features.SessionExerciseFeature.RecordPerformedExercise.Orchestrators;
using TrainingService.Features.Shared;

namespace TrainingService.Features.SessionExerciseFeature.RecordPerformedExercise.Endpoints
{
    public static class RecordPerformedExerciseEndpoint
    {
        public static void MapRecordPerformedExerciseEndpoint(
    this IEndpointRouteBuilder app)
        {
            app.MapPost("/api/workout-sessions/exercises/performed", async (
                [FromServices] IMediator mediator,
                [FromBody] RecordSessionExerciseOrchestrator request,
                CancellationToken ct) =>
            {
                var result = await mediator.Send(request, ct);
                var response = EndpointResponse<RecordPerformedExerciseDto>.FromResult(result);

                return Results.Json(response, statusCode: result.StatusCode);
            })
            .WithName("RecordPerformedExercise")
            .WithTags("WorkoutSessions")
            .RequireAuthorization();
        }
    }
}
