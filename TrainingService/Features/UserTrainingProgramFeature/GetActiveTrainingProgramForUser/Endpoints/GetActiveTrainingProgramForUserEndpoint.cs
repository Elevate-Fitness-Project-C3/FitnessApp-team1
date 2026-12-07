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
                    ClaimsPrincipal user,
                    CancellationToken ct) =>
                {
                    var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                    if (!Guid.TryParse(userIdClaim, out var userId))
                    {
                        return Results.Unauthorized();
                    }


                    var result = await mediator.Send(
                        new GetActiveTrainingProgramForUserOrchestrator(userId),
                        ct);

                    if (result.Data == null)
                    {
                        return Results.NotFound(result);
                    }

                    return Results.Ok(result);
                });
                //.RequireAuthorization();
        }
    }
}
