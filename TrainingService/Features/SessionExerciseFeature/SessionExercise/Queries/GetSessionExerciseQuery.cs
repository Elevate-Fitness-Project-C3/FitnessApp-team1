using MediatR;
using TrainingService.Features.Shared;
using TrainingService.Features.SessionExerciseFeature.DTOs.RecordPerformedExercises;

namespace TrainingService.Features.SessionExerciseFeature.SessionExercise.Queries;

public record GetSessionExerciseQuery(
    Guid? SessionExerciseId,
    Guid WorkoutSessionId,
    Guid WorkoutExerciseId
) : IRequest<RequestResponse<ExistingSessionExerciseDto>>;