using MediatR;
using TrainingService.Features.Shared;

namespace TrainingService.Features.TrainingPrograms.SwitchTrainingProgram.Commands
{
    public record StopActiveTrainingProgramCommand(Guid AttemptId) : IRequest<RequestResponse<Unit>>;
}
