using FitnessApp.Auth;
using MediatR;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;
using TrainingService.Features.Shared;
using TrainingService.Features.WorkoutSessionFeature.CreateWorkoutSession.orchestrators;
using TrainingService.ViewModels.TrainingProgram;

namespace TrainingService.Features.WorkoutSessionFeature.CreateWorkoutSession.Endpoints
{
    public static class StartWorkoutSessionEndpoint
    {
        public static void MapStartWorkoutSessionEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPost("/api/training/workout-session/start",
                async(
                    IMediator mediator,
                    [FromQuery] Guid programWorkoutSlotId,
                    ICurrentUser currentUser,
                    CancellationToken ct) =>
                {
                    var result = await mediator.Send(new StartWorkoutSessionOrchestrator(programWorkoutSlotId,currentUser.UserId), ct);
                    EndpointResponse<Guid> response = result.Success
                        ? new EndpointResponse<Guid>(true, result.StatusCode, result.Message, result.Data)
                        : new EndpointResponse<Guid>(false, result.StatusCode, result.Message);

                    return Results.Json(response, statusCode: result.StatusCode);
                })
                .WithName("StartWorkoutSession")
                .WithTags("WorkoutSession")
                .RequireAuthorization();
        }
    }
}
