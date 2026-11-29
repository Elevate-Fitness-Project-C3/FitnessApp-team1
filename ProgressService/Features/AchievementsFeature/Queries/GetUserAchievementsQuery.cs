using MediatR;
using ProgressService.Features.AchievementsFeature.DTOs;
using ProgressService.Shared;

namespace ProgressService.Features.AchievementsFeature.Queries
{
    public record GetUserAchievementsQuery(Guid UserId) : IRequest<RequestResponse<List<UserAchievementDto>>>;
}
