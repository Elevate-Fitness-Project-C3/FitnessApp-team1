using TrainingService.Domain.Enums;

namespace TrainingService.Features.WorkoutTemplates.GetWorkoutById.Endpoints.ViewModels
{
    public record GetWorkoutByIdVM(
        Guid Id,
        string Title,
        string? Description,
        ExperienceLevel Difficulty,
        int EstimatedDurationMinutes
    );
}
