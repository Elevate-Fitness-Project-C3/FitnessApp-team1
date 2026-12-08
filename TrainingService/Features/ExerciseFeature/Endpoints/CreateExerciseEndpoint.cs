using FitnessApp.Auth;
using MediatR;
using TrainingService.Features.ExerciseFeature.Commands;
using TrainingService.Features.Shared;

namespace TrainingService.Features.ExerciseFeature.Endpoints;

public static class CreateExerciseEndpoint
{
    public static void MapCreateExerciseEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/exercises", async (IMediator mediator, CreateExerciseCommand request, CancellationToken ct) =>
        {
            var result = await mediator.Send(request, ct);
            return Results.Json(EndpointResponse<Guid>.FromResult(result), statusCode: result.StatusCode);
        })
        .WithName("CreateExercise")
        .WithTags("Exercises")
        .RequireAuthorization("Admin");
    }
}
