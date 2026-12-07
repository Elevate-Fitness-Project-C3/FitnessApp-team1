using FitnessApp.Auth;
using MediatR;
using TrainingService.Features.ExerciseFeature.Commands;
using TrainingService.Features.Shared;

namespace TrainingService.Features.ExerciseFeature.Endpoints;

public static class UpdateExerciseDescriptionEndpoint
{
    public static void MapUpdateExerciseDescriptionEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/api/exercises/{exerciseId:guid}/description", async (IMediator mediator, Guid exerciseId, UpdateExerciseDescriptionRequest request, CancellationToken ct) =>
        {
            var result = await mediator.Send(new UpdateExerciseDescriptionCommand(exerciseId, request.Description), ct);
            return Results.Json(EndpointResponse<Unit>.FromResult(result), statusCode: result.StatusCode);
        }).WithName("UpdateExerciseDescription").WithTags("Exercises")
          .RequireAuthorization(AuthPolicies.AdminOnly);
    }
}

public sealed record UpdateExerciseDescriptionRequest(string Description);
