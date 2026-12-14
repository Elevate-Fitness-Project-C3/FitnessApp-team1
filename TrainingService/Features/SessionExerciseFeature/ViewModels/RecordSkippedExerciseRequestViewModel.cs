namespace TrainingService.Features.SessionExerciseFeature.ViewModels
{
    public record RecordSkippedExerciseRequestViewModel
    (
        Guid WorkoutSessionId,
        Guid WorkoutExerciseId
    );
}
