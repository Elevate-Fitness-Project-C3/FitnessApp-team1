namespace IdentityService.Application.EmailVerification;

public sealed record UserEmailInfo(Guid UserId, string Email, bool EmailConfirmed);


public interface IUserEmailStore
{
    Task<UserEmailInfo?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task MarkEmailConfirmedAsync(Guid userId, CancellationToken ct = default);
}

public interface IEmailSender
{
    Task SendVerificationCodeAsync(string toEmail, string code, string body, CancellationToken ct = default);
}

public enum VerificationError
{
    CodeInvalid,
    CodeExpired,
    CodeLocked,
    CodeAlreadyUsed
}

public sealed record VerifyResult(bool Succeeded, VerificationError? Error)
{
    public static VerifyResult Success { get; } = new(true, null);
    public static VerifyResult Fail(VerificationError error) => new(false, error);
}

public interface IEmailVerificationService
{

    Task IssueAsync(Guid userId, string email, CancellationToken ct = default);

    Task<VerifyResult> VerifyAsync(string email, string code, CancellationToken ct = default);


    Task ResendAsync(string email, CancellationToken ct = default);
}
