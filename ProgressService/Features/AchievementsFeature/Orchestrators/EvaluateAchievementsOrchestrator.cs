using MediatR;
using ProgressService.Shared;

namespace ProgressService.Features.AchievementsFeature.Orchestrators
{
    public record EvaluateAchievementsOrchestrator(Guid UserId) : IRequest<RequestResponse<int>>;
}
