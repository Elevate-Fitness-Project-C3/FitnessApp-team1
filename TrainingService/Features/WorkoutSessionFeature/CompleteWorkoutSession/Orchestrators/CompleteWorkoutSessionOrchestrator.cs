using MediatR;
using TrainingService.Features.Shared;

namespace TrainingService.Features.WorkoutSessionFeature.CompleteWorkoutSession.Orchestrators
{
    public record CompleteWorkoutSessionOrchestrator(Guid UserId, Guid WorkoutSessionId)
     : IRequest<RequestResponse<Guid>>;
}
