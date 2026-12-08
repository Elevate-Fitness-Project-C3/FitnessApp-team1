using MediatR;
using TrainingService.Features.Shared;
using TrainingService.Features.UserTrainingProgramFeature.GetActiveTrainingProgramForUser.DTOs;

namespace TrainingService.Features.UserTrainingProgramFeature.GetCompletedProgramSlots.Queries
{
    public record GetCompletedProgramSlotsQuery(Guid AttemptId) : IRequest<RequestResponse<List<CompletedProgramSlotDto>>>;
}
