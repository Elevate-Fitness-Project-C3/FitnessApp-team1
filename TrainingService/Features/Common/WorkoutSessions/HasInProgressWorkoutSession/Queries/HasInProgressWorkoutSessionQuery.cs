using MediatR;
using TrainingService.Features.Shared;

namespace TrainingService.Features.Common.WorkoutSessions.HasInProgressWorkoutSession.Queries
{
    public record HasInProgressWorkoutSessionQuery(Guid UserId): IRequest<RequestResponse<bool>>;
}
