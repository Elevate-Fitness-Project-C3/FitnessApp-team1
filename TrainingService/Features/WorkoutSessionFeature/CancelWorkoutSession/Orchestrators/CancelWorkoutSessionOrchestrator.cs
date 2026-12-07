using MediatR;
using TrainingService.Features.Shared;

namespace TrainingService.Features.WorkoutSessionFeature.CancelWorkoutSession.Orchestrators
{
    public record CancelWorkoutSessionOrchestrator(Guid WorkoutSessionId)
    : IRequest<RequestResponse<Guid>>;
}

