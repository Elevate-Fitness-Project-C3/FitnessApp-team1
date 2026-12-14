using TrainingService.Domain.Enums;

namespace TrainingService.Features.SessionExerciseFeature.ViewModels
{
    public record RecordSessionExerciseViewModel
    (
        Guid? SessionExerciseId,
        Guid WorkoutSessionId,
        Guid WorkoutExerciseId,
        PerformedStatus Status,
        int? CompletedSets,
        int? CompletedReps,
        int? DurationSeconds,
        decimal? WeightKg
    );
}