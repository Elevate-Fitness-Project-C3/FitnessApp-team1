using FluentValidation;
using TrainingService.Features.WorkoutTemplates.DeleteWorkout.Orchestrator;

namespace TrainingService.Features.WorkoutTemplates.DeleteWorkout.Validators
{
    public class DeleteWorkoutOrchestratorValidator : AbstractValidator<DeleteWorkoutOrchestrator>
    {
        public DeleteWorkoutOrchestratorValidator()
        {
            RuleFor(x => x.WorkoutId)
                .NotEmpty().WithMessage("Workout ID is required.");
        }
    }
}
