using MediatR;
using Microsoft.EntityFrameworkCore;
using ProgressService.Domain.Entities;
using ProgressService.Domain.IRepositories;
using ProgressService.Features.AchievementsFeature.DTOs;
using ProgressService.Features.AchievementsFeature.Queries;
using ProgressService.Shared;

namespace ProgressService.Features.AchievementsFeature.Handlers
{
    public class GetAchievementCatalogQueryHandler : IRequestHandler<GetAchievementCatalogQuery, RequestResponse<List<AchievementDto>>>
    {
        private readonly IGenericRepository<Achievement> _repo;
        public GetAchievementCatalogQueryHandler(IGenericRepository<Achievement> repo) => _repo = repo;
        public async Task<RequestResponse<List<AchievementDto>>> Handle(GetAchievementCatalogQuery request, CancellationToken cancellationToken)
        {
            var data = await _repo.GetAll()
                .AsNoTracking()
                .Select(a => new AchievementDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Description = a.Description,
                    RuleCode = a.RuleCode
                })
                .ToListAsync(cancellationToken);

            return RequestResponse<List<AchievementDto>>.Ok(data);
        }
    }
}
