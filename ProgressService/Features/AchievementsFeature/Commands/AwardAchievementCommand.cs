using MediatR;

namespace ProgressService.Features.AchievementsFeature.Commands
{
    public record AwardAchievementCommand(Guid UserId, Guid AchievementId, DateTime EarnedAtUtc) : IRequest;
}
