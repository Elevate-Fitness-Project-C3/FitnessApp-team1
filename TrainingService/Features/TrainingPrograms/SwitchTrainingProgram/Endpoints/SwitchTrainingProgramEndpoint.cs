using FitnessApp.Auth;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TrainingService.Features.Shared;
using TrainingService.Features.TrainingPrograms.SwitchTrainingProgram.Orchestrator;

namespace TrainingService.Features.TrainingPrograms.SwitchTrainingProgram.Endpoints
{
    public static class SwitchTrainingProgramEndpoint
    {
        public static void MapSwitchTrainingProgramEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPost("/api/training-programs/{newProgramId:guid}/switch", async (
                [FromRoute] Guid newProgramId,
                [FromQuery] bool acceptWarnings,
                ICurrentUser currentUser,
                IMediator mediator,
                CancellationToken ct) =>
            {
                var result = await mediator.Send(
                    new SwitchTrainingProgramOrchestrator(newProgramId, acceptWarnings, currentUser.UserId), ct);
                var response = EndpointResponse<Unit>.FromResult(result);
                return Results.Json(response, statusCode: response.StatusCode);
            })
            .WithTags("TrainingPrograms")
            .WithName("SwitchTrainingProgram")
            .RequireAuthorization();
        }
    }
}
