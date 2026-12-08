using MediatR;
using TrainingService.Features.Shared;

namespace TrainingService.Features.TrainingPrograms.SwitchTrainingProgram.Orchestrator
{
    public record SwitchTrainingProgramOrchestrator(Guid NewProgramId, bool AcceptWarnings, Guid UserId): IRequest<RequestResponse<Unit>>;
}
