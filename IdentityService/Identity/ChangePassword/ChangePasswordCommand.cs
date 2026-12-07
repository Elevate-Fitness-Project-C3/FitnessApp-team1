using MediatR;

namespace IdentityService.Identity.ChangePassword;

public sealed record ChangePasswordCommand(Guid UserId, string CurrentPassword, string NewPassword)
    : IRequest<ChangePasswordResult>;

public enum ChangePasswordStatus
{
    Success,
    UserNotFound,
    InvalidCurrentPassword,
    UnchangedPassword,
    InvalidNewPassword
}

public sealed record ChangePasswordResult(ChangePasswordStatus Status, string[]? Errors = null);
