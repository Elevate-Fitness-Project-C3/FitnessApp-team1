using MediatR;
using TrainingService.Features.Shared;
using TrainingService.Features.WorkoutSessionFeature.Dtos;

namespace TrainingService.Features.WorkoutSessionFeature.WorkoutSlotForUser.Queries
{
    public record ExistingWorkoutSlotQuery(Guid ProgramWorkoutSlotId) : IRequest<RequestResponse<WorkoutSlotDto>>;
}
