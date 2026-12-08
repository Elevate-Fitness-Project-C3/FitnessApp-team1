using TrainingService.Domain.Enums;

namespace TrainingService.Features.WorkoutTemplates.CreateWorkout.Endpoints.ViewModels
{
    public record CreateWorkoutVM(
        string Title,
        string? Description,
        ExperienceLevel Difficulty,
        int EstimatedDurationMinutes
    );
}
