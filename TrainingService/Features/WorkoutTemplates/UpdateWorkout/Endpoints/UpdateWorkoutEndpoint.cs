using FitnessApp.Auth;
using MediatR;
using TrainingService.Features.Shared;
using TrainingService.Features.WorkoutTemplates.UpdateWorkout.Endpoints.ViewModels;
using TrainingService.Features.WorkoutTemplates.UpdateWorkout.Orchestrator;

namespace TrainingService.Features.WorkoutTemplates.UpdateWorkout.Endpoints
{
    public static class UpdateWorkoutEndpoint
    {
        public static void MapUpdateWorkoutEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPut("/api/workouts/{id}", async (Guid id, UpdateWorkoutVM vm, IMediator mediator, CancellationToken cancellationToken) =>
            {
                var command = new UpdateWorkoutOrchestrator(
                    id,
                    vm.Title,
                    vm.Description,
                    vm.Difficulty,
                    vm.EstimatedDurationMinutes
                );

                var result = await mediator.Send(command, cancellationToken);
                var response = EndpointResponse<Unit>.FromResult(result);
                return Results.Json(response, statusCode: response.StatusCode);
            })
            .WithTags("Workouts")
            .WithName("UpdateWorkout")
            .RequireAdmin();
        }
    }
}
