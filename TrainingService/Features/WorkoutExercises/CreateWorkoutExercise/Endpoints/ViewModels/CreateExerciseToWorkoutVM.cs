namespace TrainingService.Features.WorkoutExercises.CreateWorkoutExercise.Endpoints.ViewModels
{
    public record AddExerciseToWorkoutVM(
        Guid ExerciseId,
        int OrderIndex,
        int? TargetSets,
        int? TargetReps,
        int? TargetDurationSeconds
    );
}
