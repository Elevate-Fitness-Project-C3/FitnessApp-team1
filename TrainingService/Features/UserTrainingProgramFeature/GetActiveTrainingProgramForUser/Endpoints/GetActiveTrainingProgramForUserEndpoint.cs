using FitnessApp.Auth;
using MediatR;
using System.Security.Claims;
using TrainingService.Features.UserTrainingProgramFeature.GetActiveTrainingProgramForUser.Orchestrator;

namespace TrainingService.Features.UserTrainingProgramFeature.GetActiveTrainingProgramForUser.Endpoints
{
    public static class GetActiveTrainingProgramForUserEndpoint
    {
        public static void MapGetActiveTrainingProgramForUserEndpoint(
        this IEndpointRouteBuilder app)
        {
            app.MapGet("/api/training/user/active-program",
                async (
                    IMediator mediator,
                    ICurrentUser currentUser,
                    CancellationToken ct) =>
                {
                    var result = await mediator.Send(
                        new GetActiveTrainingProgramForUserOrchestrator(currentUser.UserId),
                        ct);

                    if (result.Data == null)
                        return Results.NotFound(result);

                    return Results.Ok(result);
                })
                .WithName("GetActiveTrainingProgramForUser")
                .WithTags("UserTrainingPrograms")
                .RequireAuthorization();
        }
    }
}
