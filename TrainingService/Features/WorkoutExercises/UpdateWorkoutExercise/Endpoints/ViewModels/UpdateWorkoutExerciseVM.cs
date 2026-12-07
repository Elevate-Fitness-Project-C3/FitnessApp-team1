namespace TrainingService.Features.WorkoutExercises.UpdateWorkoutExercise.Endpoints.ViewModels
{
    public record UpdateWorkoutExerciseVM(
        int OrderIndex,
        int? TargetSets,
        int? TargetReps,
        int? TargetDurationSeconds
    );
}
