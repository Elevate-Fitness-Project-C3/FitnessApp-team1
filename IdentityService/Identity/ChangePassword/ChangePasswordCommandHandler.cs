using IdentityService.Application.Sessions;
using IdentityService.Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IdentityService.Identity.ChangePassword;

public sealed class ChangePasswordCommandHandler(
    UserManager<AppUser> userManager,
    IRefreshSessionRevoker refreshSessions,
    TimeProvider time)
    : IRequestHandler<ChangePasswordCommand, ChangePasswordResult>
{
    public async Task<ChangePasswordResult> Handle(
        ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByIdAsync(request.UserId.ToString());
        if (user is null || !user.IsEnabled || !user.EmailConfirmed)
            return new(ChangePasswordStatus.UserNotFound);

        if (!await userManager.CheckPasswordAsync(user, request.CurrentPassword))
            return new(ChangePasswordStatus.InvalidCurrentPassword);

        if (await userManager.CheckPasswordAsync(user, request.NewPassword))
            return new(ChangePasswordStatus.UnchangedPassword);

        var result = await userManager.ChangePasswordAsync(
            user, request.CurrentPassword, request.NewPassword);

        if (!result.Succeeded)
        {
            if (result.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.PasswordMismatch)))
                return new(ChangePasswordStatus.InvalidCurrentPassword);

            return new(ChangePasswordStatus.InvalidNewPassword,
                result.Errors.Select(e => e.Description).ToArray());
        }

        // Integration point: the existing revoker still requires refresh-session persistence.
        await refreshSessions.RevokeAllAsync(user.Id, time.GetUtcNow().UtcDateTime, cancellationToken);
        return new(ChangePasswordStatus.Success);
    }
}
