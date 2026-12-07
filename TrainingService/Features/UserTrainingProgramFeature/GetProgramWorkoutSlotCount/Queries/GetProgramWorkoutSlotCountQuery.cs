using MediatR;
using TrainingService.Features.Shared;

namespace TrainingService.Features.UserTrainingProgramFeature.GetProgramWorkoutSlotCount.Queries
{
    public record GetProgramWorkoutSlotCountQuery(Guid ProgramId)
        : IRequest<RequestResponse<int>>;
}
