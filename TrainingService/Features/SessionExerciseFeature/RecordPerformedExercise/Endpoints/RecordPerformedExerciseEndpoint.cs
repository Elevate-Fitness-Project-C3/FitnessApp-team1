using FitnessApp.Auth;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Features.SessionExerciseFeature.DTOs.RecordPerformedExercises;
using TrainingService.Features.SessionExerciseFeature.RecordPerformedExercise.Orchestrators;
using TrainingService.Features.SessionExerciseFeature.ViewModels;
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
                [FromBody] RecordSessionExerciseViewModel vm,
                ICurrentUser currentUser,
                CancellationToken ct) =>
            {
                var result = await mediator.Send(new RecordSessionExerciseOrchestrator(
                    currentUser.UserId,
                    vm.SessionExerciseId,
                    vm.WorkoutSessionId,
                    vm.WorkoutExerciseId,
                    vm.Status,
                    vm.CompletedSets,
                    vm.CompletedReps,
                    vm.DurationSeconds,
                    vm.WeightKg
                    ), 
                    ct);
                var response = EndpointResponse<RecordPerformedExerciseDto>.FromResult(result);

                return Results.Json(response, statusCode: result.StatusCode);
            })
            .WithName("RecordPerformedExercise")
            .WithTags("WorkoutSessions")
            .RequireAuthorization();
        }
    }
}
