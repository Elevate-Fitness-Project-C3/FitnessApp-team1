using FluentValidation;

namespace IdentityService.Identity.ChangePassword;

public sealed class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.CurrentPassword).NotEmpty().WithMessage("is required.");
        RuleFor(x => x.NewPassword).NotEmpty().WithMessage("is required.");
    }
}
