using MediatR;
using TrainingService.Features.Shared;

namespace TrainingService.Features.WorkoutSessionFeature.CancelWorkoutSession.Commands
{
    public record CancelWorkoutSessionCommand(Guid WorkoutSessionId)
    : IRequest<RequestResponse<Guid>>;
}
