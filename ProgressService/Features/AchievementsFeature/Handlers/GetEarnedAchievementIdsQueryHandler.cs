using MediatR;
using Microsoft.EntityFrameworkCore;
using ProgressService.Domain.Entities;
using ProgressService.Domain.IRepositories;
using ProgressService.Features.AchievementsFeature.Queries;
using ProgressService.Shared;

namespace ProgressService.Features.AchievementsFeature.Handlers
{
    public class GetEarnedAchievementIdsQueryHandler : IRequestHandler<GetEarnedAchievementIdsQuery, RequestResponse<List<Guid>>>
    {
        private readonly IGenericRepository<UserAchievement> _repo;
        public GetEarnedAchievementIdsQueryHandler(IGenericRepository<UserAchievement> repo) => _repo = repo;
        public async Task<RequestResponse<List<Guid>>> Handle(GetEarnedAchievementIdsQuery request, CancellationToken cancellationToken)
        {
            var data = await _repo.GetAll()
                .AsNoTracking()
                .Where(ua => ua.UserId == request.UserId)
                .Select(ua => ua.AchievementId)
                .ToListAsync(cancellationToken);

            return RequestResponse<List<Guid>>.Ok(data);
        }
    }
}
