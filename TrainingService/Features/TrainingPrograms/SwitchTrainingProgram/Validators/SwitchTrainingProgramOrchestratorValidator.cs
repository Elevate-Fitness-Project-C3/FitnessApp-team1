using FluentValidation;
using TrainingService.Features.TrainingPrograms.SwitchTrainingProgram.Orchestrator;

namespace TrainingService.Features.TrainingPrograms.SwitchTrainingProgram.Validators
{
    public class SwitchTrainingProgramOrchestratorValidator : AbstractValidator<SwitchTrainingProgramOrchestrator>
    {
        public SwitchTrainingProgramOrchestratorValidator()
        {
            RuleFor(x => x.NewProgramId).NotEmpty().WithMessage("NewProgramId is required.");
        }
    }
}
