using TrainingService.Domain.Enums;

namespace TrainingService.Features.Workouts.UpdateWorkout.Endpoints.ViewModels
{
    public record UpdateWorkoutVM(
        string Title,
        string? Description,
        ExperienceLevel Difficulty,
        int EstimatedDurationMinutes
    );
}
