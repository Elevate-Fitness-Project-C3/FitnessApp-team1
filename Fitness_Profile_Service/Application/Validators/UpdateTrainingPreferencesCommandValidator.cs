using FitnessProfileService.Application.Commands;
using FitnessProfileService.Domain;
using FluentValidation;

namespace FitnessProfileService.Application.Validators;

public sealed class UpdateTrainingPreferencesCommandValidator
    : AbstractValidator<UpdateTrainingPreferencesCommand>
{
    public UpdateTrainingPreferencesCommandValidator()
    {
        RuleFor(command => command.Request.TrainingExperienceLevel)
            .IsInEnum();

        RuleFor(command => command.Request.PhysicalActivityLevel)
            .IsInEnum();

        RuleFor(command => command.Request.AvailableDaysPerWeek)
            .InclusiveBetween(
                ProfileRules.MinAvailableDaysPerWeek,
                ProfileRules.MaxAvailableDaysPerWeek);
    }
}
