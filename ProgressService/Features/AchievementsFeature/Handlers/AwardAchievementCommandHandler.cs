using MediatR;
using ProgressService.Domain.Entities;
using ProgressService.Domain.IRepositories;
using ProgressService.Features.AchievementsFeature.Commands;

namespace ProgressService.Features.AchievementsFeature.Handlers
{
    public class AwardAchievementCommandHandler : IRequestHandler<AwardAchievementCommand>
    {
        private readonly IGenericRepository<UserAchievement> _repo;
        public AwardAchievementCommandHandler(IGenericRepository<UserAchievement> repo) => _repo = repo;

        public Task<Unit> Handle(AwardAchievementCommand r, CancellationToken cancellationToken)
        {
            _repo.Add(new UserAchievement { UserId = r.UserId, AchievementId = r.AchievementId, EarnedAtUtc = r.EarnedAtUtc });
            return Task.FromResult(Unit.Value);
        }
    }
}
