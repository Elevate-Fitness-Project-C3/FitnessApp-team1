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
                return Results.Unauthorized();

            var roles = await userManager.GetRolesAsync(user);

            return Results.Ok(new
            {
                id = user.Id,
                email = user.Email,
                userName = user.UserName,
                emailConfirmed = user.EmailConfirmed,
                roles
            });
        })
        .WithTags("Account")
        .RequireAuthorization();

        return app;
    }
}
