using FitnessApp.Auth;
using IdentityService.Domain;
using Microsoft.AspNetCore.Identity;

namespace IdentityService.Identity.CurrentUser;

public static class CurrentUserEndpoints
{
    public static IEndpointRouteBuilder MapCurrentUserEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/Account/me", async (ICurrentUser currentUser, UserManager<AppUser> userManager, CancellationToken ct) =>
        {
            var user = await userManager.FindByIdAsync(currentUser.UserId.ToString());
            if (user is null)
                return Results.NotFound();

            var roles = await userManager.GetRolesAsync(user);

            return Results.Ok(new
            {
                id = user.Id,
                userName = user.UserName,
                email = user.Email,
                emailConfirmed = user.EmailConfirmed,
                isEnabled = user.IsEnabled,
                roles
            });
        })
        .WithTags("Account")
        .RequireAuthorization();

        return app;
    }
}
