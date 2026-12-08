namespace TrainingService.Features.WorkoutExercises.GetWorkoutExercises.Endpoints.ViewModels
{
    public record WorkoutExerciseItemVM(
        Guid WorkoutExerciseId,
        Guid ExerciseId,
        string ExerciseName,
        int OrderIndex,
        int? TargetSets,
        int? TargetReps,
        int? TargetDurationSeconds
    );
}
