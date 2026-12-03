using MediatR;
using Microsoft.EntityFrameworkCore;
using ProgressService.Domain.Entities;
using ProgressService.Domain.IRepositories;
using ProgressService.Features.AchievementsFeature.DTOs;
using ProgressService.Features.AchievementsFeature.Queries;
using ProgressService.Shared;

namespace ProgressService.Features.AchievementsFeature.Handlers
{
    public class GetUserAchievementsQueryHandler : IRequestHandler<GetUserAchievementsQuery, RequestResponse<List<UserAchievementDto>>>
    {
        private readonly IGenericRepository<UserAchievement> _repo;
        public GetUserAchievementsQueryHandler(IGenericRepository<UserAchievement> repo) => _repo = repo;
        public async Task<RequestResponse<List<UserAchievementDto>>> Handle(GetUserAchievementsQuery request, CancellationToken cancellationToken)
        {
            var data = await _repo.GetAll()
                .AsNoTracking()
                .Where(ua => ua.UserId == request.UserId)
                .OrderByDescending(ua => ua.EarnedAtUtc)
                .Select(ua => new UserAchievementDto
                {
                    AchievementName = ua.Achievement.Name,
                    Description = ua.Achievement.Description,
                    EarnedAtUtc = ua.EarnedAtUtc
                })
                .ToListAsync(cancellationToken);

            return RequestResponse<List<UserAchievementDto>>.Ok(data);
        }
    }
}
