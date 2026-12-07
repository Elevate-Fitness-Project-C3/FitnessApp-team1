using MediatR;
using ProgressService.Shared;

namespace ProgressService.Features.AchievementsFeature.Queries
{
    public record GetEarnedAchievementIdsQuery(Guid UserId) : IRequest<RequestResponse<List<Guid>>>;
}
