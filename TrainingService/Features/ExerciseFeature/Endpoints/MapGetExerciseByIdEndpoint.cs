using FitnessApp.Auth;
using MediatR;
using TrainingService.Features.ExerciseFeature.Queries;
using TrainingService.Features.Shared;
using TrainingService.Mapping;
using TrainingService.ViewModels.Exercise;

namespace TrainingService.Features.ExerciseFeature.Endpoints;

public static class GetExerciseByIdEndpoint
{
    public static void MapGetExerciseByIdEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/exercises/{id:guid}", async (IMediator mediator, Guid id, CancellationToken ct) =>
        {
            var result = await mediator.Send(new GetExerciseByIdQuery(id), ct);
            var mapped = result.Success
                ? RequestResponse<ExerciseViewModel>.Ok(result.Data!.ToExerciseViewModel(), result.Message, result.StatusCode)
                : RequestResponse<ExerciseViewModel>.Fail(result.Message, result.StatusCode, result.Errors);
            return Results.Json(EndpointResponse<ExerciseViewModel>.FromResult(mapped), statusCode: mapped.StatusCode);
        }).WithName("GetExerciseById").WithTags("Exercises")
          .RequireAuthorization(AuthPolicies.AdminOnly);
    }
}
