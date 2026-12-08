using FitnessApp.Auth;
using FluentValidation;
using MediatR;

namespace IdentityService.Identity.ChangePassword;

public sealed record ChangePasswordRequest(string? CurrentPassword, string? NewPassword);

public static class ChangePasswordEndpoints
{
    public static IEndpointRouteBuilder MapChangePasswordEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/Account/ChangePassword", async (
            ChangePasswordRequest request,
            ICurrentUser currentUser,
            IValidator<ChangePasswordCommand> validator,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var command = new ChangePasswordCommand(currentUser.UserId,
                request.CurrentPassword ?? "", request.NewPassword ?? "");

            var validation = await validator.ValidateAsync(command, ct);
            if (!validation.IsValid)
                return Results.ValidationProblem(validation.Errors
                    .GroupBy(e => char.ToLowerInvariant(e.PropertyName[0]) + e.PropertyName[1..])
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()));

            var result = await mediator.Send(command, ct);
            return result.Status switch
            {
                ChangePasswordStatus.Success => Results.Ok(new { message = "Password changed successfully." }),
                ChangePasswordStatus.UserNotFound => Results.Problem(
                    statusCode: StatusCodes.Status401Unauthorized,
                    title: "Unauthorized",
                    detail: "The authenticated user is unavailable.",
                    extensions: new Dictionary<string, object?> { ["code"] = "user_not_found" }),
                ChangePasswordStatus.InvalidCurrentPassword => Results.Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid current password",
                    detail: "The current password is incorrect.",
                    extensions: new Dictionary<string, object?> { ["code"] = "invalid_current_password" }),
                ChangePasswordStatus.UnchangedPassword => Results.ValidationProblem(
                    new Dictionary<string, string[]> { ["newPassword"] = ["must be different from the current password."] }),
                _ => Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["newPassword"] = result.Errors ?? ["Password change failed."]
                })
            };
        })
        .WithTags("Account")
        .RequireAuthorization();

        return app;
    }
}
