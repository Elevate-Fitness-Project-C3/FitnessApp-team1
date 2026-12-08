using FitnessApp.Auth;
using MediatR;
using TrainingService.Features.Shared;
using TrainingService.Features.WorkoutTemplates.CreateWorkout.Commands;
using TrainingService.Features.WorkoutTemplates.CreateWorkout.Endpoints.ViewModels;

namespace TrainingService.Features.WorkoutTemplates.CreateWorkout.Endpoints
{
    public static class CreateWorkoutEndpoint
    {
        public static void MapCreateWorkoutEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPost("/api/workouts", async (CreateWorkoutVM request, IMediator mediator, CancellationToken cancellationToken) =>
            {
                var command = new CreateWorkoutCommand(
                    request.Title,
                    request.Description,
                    request.Difficulty,
                    request.EstimatedDurationMinutes
                );

                var result = await mediator.Send(command, cancellationToken);
                var response = EndpointResponse<Unit>.FromResult(result);
                return Results.Json(response, statusCode: response.StatusCode);
            })
            .WithTags("Workouts")
            .WithName("CreateWorkout")
            .RequireAdmin();

        }
    }
}
