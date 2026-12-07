using MediatR;
using TrainingService.Features.Shared;

namespace TrainingService.Features.UserTrainingProgramFeature.CompleteUserTrainingProgram.Commands
{
    public record CompleteUserTrainingProgramCommand(Guid AttemptId, Guid UserId)
        : IRequest<RequestResponse<Guid>>;
}
