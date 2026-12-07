using MediatR;
using TrainingService.Features.Shared;
using TrainingService.Features.TrainingProgramFeature.GetActiveTrainingProgramForUser;

namespace TrainingService.Features.UserTrainingProgramFeature.GetActiveTrainingProgramForUser.Orchestrator
{
    public record GetActiveTrainingProgramForUserOrchestrator(Guid UserId) 
        : IRequest<RequestResponse<GetActiveTrainingProgramForUserDto>>;
}
