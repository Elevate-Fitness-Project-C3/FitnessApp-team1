using MediatR;
using ProgressService.Features.AchievementsFeature.DTOs;
using ProgressService.Shared;

namespace ProgressService.Features.AchievementsFeature.Queries
{
    public record GetAchievementCatalogQuery : IRequest<RequestResponse<List<AchievementDto>>>;
}
