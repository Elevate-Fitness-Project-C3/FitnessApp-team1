using MediatR;
using TrainingService.Features.Shared;
using TrainingService.Features.WorkoutTemplates.GetWorkoutById.Dtos;

namespace TrainingService.Features.WorkoutTemplates.GetWorkoutById.Queries
{
    public record GetWorkoutByIdQuery(Guid WorkoutId) : IRequest<RequestResponse<WorkoutByIdDto>>;
}
