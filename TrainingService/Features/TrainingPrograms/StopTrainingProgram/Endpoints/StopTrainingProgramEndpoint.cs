using FitnessApp.Auth;
using MediatR;
using TrainingService.Features.Shared;
using TrainingService.Features.TrainingPrograms.StopTrainingProgram.Commands;

namespace TrainingService.Features.TrainingPrograms.StopTrainingProgram.Endpoints
{
    public static class StopTrainingProgramEndpoint
    {
        public static void MapStopTrainingProgramEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPost("/api/training-programs/stop", async (
                ICurrentUser currentUser,
                IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(new StopTrainingProgramCommand(currentUser.UserId), ct);
                var response = EndpointResponse<Unit>.FromResult(result);
                return Results.Json(response, statusCode: response.StatusCode);
            })
             .WithTags("TrainingPrograms")
            .WithName("StopTrainingProgram")
            .RequireAuthorization();
        }
    }
}
