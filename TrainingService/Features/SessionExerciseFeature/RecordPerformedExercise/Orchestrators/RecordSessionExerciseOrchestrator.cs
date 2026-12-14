using MediatR;
using TrainingService.Domain.Enums;
using TrainingService.Features.Shared;
using TrainingService.Features.SessionExerciseFeature.DTOs.RecordPerformedExercises;

namespace TrainingService.Features.SessionExerciseFeature.RecordPerformedExercise.Orchestrators;

public record RecordSessionExerciseOrchestrator(
    Guid UserId,
    Guid? SessionExerciseId,
    Guid WorkoutSessionId,
    Guid WorkoutExerciseId,
    PerformedStatus Status,
    int? CompletedSets,
    int? CompletedReps,
    int? DurationSeconds,
    decimal? WeightKg
) : IRequest<RequestResponse<RecordPerformedExerciseDto>>;