using FitnessApp.Auth;
using MediatR;
using TrainingService.Features.ExerciseFeature.Commands;
using TrainingService.Features.Shared;

namespace TrainingService.Features.ExerciseFeature.Endpoints;

public static class DeactivateExerciseEndpoint
{
    public static void MapDeactivateExerciseEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPatch("/api/exercises/{exerciseId:guid}/deactivate", async (IMediator mediator, Guid exerciseId, CancellationToken ct) =>
        {
            var result = await mediator.Send(new DeactivateExerciseCommand(exerciseId), ct);
            return Results.Json(EndpointResponse<Unit>.FromResult(result), statusCode: result.StatusCode);
        }).WithName("DeactivateExercise").WithTags("Exercises")
        .AllowAnonymous();
          //.RequireAuthorization(AuthPolicies.AdminOnly);
    }
}
