using FitnessApp.Auth;
using MediatR;
using TrainingService.Features.ExerciseFeature.Queries;
using TrainingService.Features.Shared;
using TrainingService.Mapping;
using TrainingService.ViewModels.Exercise;

namespace TrainingService.Features.ExerciseFeature.Endpoints;

public static class BrowseExercisesEndpoint
{
    public static void MapBrowseExercisesEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/exercises", async (IMediator mediator, [AsParameters] BrowseExercisesQuery request, CancellationToken ct) =>
        {
            var result = await mediator.Send(request, ct);
            var mapped = result.Success
                ? RequestResponse<BrowseExercisesViewModel>.Ok(result.Data!.ToBrowseExercisesViewModel(), result.Message, result.StatusCode)
                : RequestResponse<BrowseExercisesViewModel>.Fail(result.Message, result.StatusCode, result.Errors);
            return Results.Json(EndpointResponse<BrowseExercisesViewModel>.FromResult(mapped), statusCode: mapped.StatusCode);
        }).WithName("BrowseExercises").WithTags("Exercises")
          .RequireAuthorization(AuthPolicies.AdminOnly);
    }
}
