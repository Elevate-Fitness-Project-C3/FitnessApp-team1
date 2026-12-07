using MediatR;
using TrainingService.Features.Shared;

namespace TrainingService.Features.TrainingPrograms.StopTrainingProgram.Commands
{
    public record StopTrainingProgramCommand(Guid UserId) : IRequest<RequestResponse<Unit>>;
}
