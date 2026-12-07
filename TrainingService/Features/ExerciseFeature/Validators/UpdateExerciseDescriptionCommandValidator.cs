using FluentValidation;
using TrainingService.Features.ExerciseFeature.Commands;

namespace TrainingService.Features.ExerciseFeature.Validators;

public sealed class UpdateExerciseDescriptionCommandValidator : AbstractValidator<UpdateExerciseDescriptionCommand>
{
    public UpdateExerciseDescriptionCommandValidator()
    {
        RuleFor(x => x.ExerciseId).NotEmpty();
        RuleFor(x => x.Description).NotEmpty()
            .Must(x => x is not null && x.Trim().Length <= ExerciseFieldLimits.Description)
            .WithMessage("Description must be at most 2000 characters after trimming.");
    }
}
