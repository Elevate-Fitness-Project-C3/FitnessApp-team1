using FluentValidation;
using TrainingService.Features.ExerciseFeature.Commands;

namespace TrainingService.Features.ExerciseFeature.Validators;

public sealed class CreateExerciseCommandValidator : AbstractValidator<CreateExerciseCommand>
{
    public CreateExerciseCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty()
            .Must(x => x is not null && x.Trim().Length <= ExerciseFieldLimits.Name)
            .WithMessage("Name must be at most 150 characters after trimming.");
        RuleFor(x => x.Description).NotEmpty()
            .Must(x => x is not null && x.Trim().Length <= ExerciseFieldLimits.Description)
            .WithMessage("Description must be at most 2000 characters after trimming.");
    }
}
