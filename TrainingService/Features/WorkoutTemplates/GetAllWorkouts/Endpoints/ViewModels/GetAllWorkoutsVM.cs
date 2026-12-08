using TrainingService.Features.WorkoutTemplates.GetAllWorkouts.Dtos;
using TrainingService.Features.WorkoutTemplates.GetAllWorkouts.Queries;

namespace TrainingService.Features.WorkoutTemplates.GetAllWorkouts.Endpoints.ViewModels
{
    public record GetAllWorkoutsVM(
        List<WorkoutItemVM> Items,
        int PageNumber,
        int PageSize,
        int TotalCount,
        int TotalPages,
        bool HasPreviousPage,
        bool HasNextPage
    );
}
