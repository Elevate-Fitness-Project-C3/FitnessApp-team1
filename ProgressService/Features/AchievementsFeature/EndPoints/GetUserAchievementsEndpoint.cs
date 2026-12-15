using MediatR;
using ProgressService.Features.AchievementsFeature.Queries;
using ProgressService.Mapping;
using ProgressService.Shared;
using ProgressService.ViewModels.UserAchievement;
using System.Security.Claims;

namespace ProgressService.Features.AchievementsFeature.EndPoints
{
    public static class GetUserAchievementsEndpoint
    {
        public static void MapGetUserAchievements(this IEndpointRouteBuilder app)
        {
            app.MapGet("/api/progress/achievements", async (ClaimsPrincipal user, IMediator _mediator , CancellationToken ct) =>
            {
                if (!Guid.TryParse(user.FindFirstValue("sub"), out var userId))
                    return Results.Json(EndpointResponse<List<UserAchievementViewModel>>.Fail("Unauthorized", 401), statusCode: 401);

                var result = await _mediator.Send(new GetUserAchievementsQuery(userId), ct);

                var mappedResult = result.Success && result.Data is not null
                    ? RequestResponse<List<UserAchievementViewModel>>.Ok( result.Data.Select(d => d.ToViewModel()).ToList())
                    : RequestResponse<List<UserAchievementViewModel>>.Fail(result.Message, result.StatusCode, result.Errors);

                return Results.Json(EndpointResponse<List<UserAchievementViewModel>>.FromResult(mappedResult), statusCode: mappedResult.StatusCode);
            })
            .RequireAuthorization();
        }
    }
}
