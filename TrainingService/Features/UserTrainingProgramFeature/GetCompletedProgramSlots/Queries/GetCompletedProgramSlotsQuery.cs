using MediatR;
using TrainingService.Features.Shared;

namespace TrainingService.Features.UserTrainingProgramFeature.GetCompletedProgramSlots.Queries
{
    public record GetCompletedProgramSlotsQuery(Guid AttemptId) : IRequest<RequestResponse<List<Guid>>>;
}
