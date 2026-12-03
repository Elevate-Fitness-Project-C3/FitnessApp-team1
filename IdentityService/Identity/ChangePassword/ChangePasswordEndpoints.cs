using FitnessApp.Auth;
using IdentityService.Domain;
using Microsoft.AspNetCore.Identity;

namespace IdentityService.Identity.ChangePassword;

public sealed record ChangePasswordRequest(string? CurrentPassword, string? NewPassword);

public static class ChangePasswordEndpoints
{
    public static IEndpointRouteBuilder MapChangePasswordEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/Account/ChangePassword", async (
            ChangePasswordRequest request,
            ICurrentUser currentUser,
            UserManager<AppUser> userManager,
            CancellationToken ct) =>
        {
            var errors = new Dictionary<string, string[]>();
            if (string.IsNullOrWhiteSpace(request.CurrentPassword))
                errors["currentPassword"] = ["is required."];
            if (string.IsNullOrWhiteSpace(request.NewPassword))
                errors["newPassword"] = ["is required."];

            if (errors.Count > 0)
                return Results.ValidationProblem(errors);

            var user = await userManager.FindByIdAsync(currentUser.UserId.ToString());
            if (user is null)
            {
                return Results.Problem(
                    statusCode: StatusCodes.Status401Unauthorized,
                    title: "Unauthorized",
                    detail: "The authenticated user no longer exists.",
                    extensions: new Dictionary<string, object?> { ["code"] = "user_not_found" });
            }

            if (!await userManager.CheckPasswordAsync(user, request.CurrentPassword!))
            {
                return Results.Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid current password",
                    detail: "The current password is incorrect.",
                    extensions: new Dictionary<string, object?> { ["code"] = "invalid_current_password" });
            }

            if (await userManager.CheckPasswordAsync(user, request.NewPassword!))
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["newPassword"] = ["must be different from the current password."]
                });
            }

            var result = await userManager.ChangePasswordAsync(
                user,
                request.CurrentPassword!,
                request.NewPassword!);

            if (result.Succeeded)
                return Results.Ok(new { message = "Password changed successfully." });

            if (result.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.PasswordMismatch)))
            {
                return Results.Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid current password",
                    detail: "The current password is incorrect.",
                    extensions: new Dictionary<string, object?> { ["code"] = "invalid_current_password" });
            }

            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["newPassword"] = result.Errors.Select(e => e.Description).ToArray()
            });
        })
        .WithTags("Account")
        .RequireAuthorization();

        return app;
    }
}
