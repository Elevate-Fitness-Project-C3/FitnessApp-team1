namespace TrainingService.Features.WorkoutExercises.GetWorkoutExercises.Endpoints.ViewModels
{
    public record GetWorkoutExercisesVM(
        Guid WorkoutId,
        string WorkoutTitle,
        List<WorkoutExerciseItemVM> Exercises
    );
}
