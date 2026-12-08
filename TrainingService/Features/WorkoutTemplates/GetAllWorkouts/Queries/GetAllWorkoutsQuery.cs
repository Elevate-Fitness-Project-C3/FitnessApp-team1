using MediatR;
using TrainingService.Domain.Enums;
using TrainingService.Features.Shared;
using TrainingService.Features.WorkoutTemplates.GetAllWorkouts.Dtos;

namespace TrainingService.Features.WorkoutTemplates.GetAllWorkouts.Queries
{
    public record GetAllWorkoutsQuery(
        int PageIndex = 1, 
        int PageSize = 10,
        string? Title = null,        
        ExperienceLevel? Difficulty = null)
        : IRequest<RequestResponse<PagedResult<WorkoutDto>>>;
}
