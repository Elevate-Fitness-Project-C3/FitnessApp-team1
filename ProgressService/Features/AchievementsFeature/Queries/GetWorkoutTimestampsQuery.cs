using MediatR;
using ProgressService.Shared;

namespace ProgressService.Features.AchievementsFeature.Queries
{
    public record GetWorkoutTimestampsQuery(Guid UserId) : IRequest<RequestResponse<List<DateTime>>>;
}
