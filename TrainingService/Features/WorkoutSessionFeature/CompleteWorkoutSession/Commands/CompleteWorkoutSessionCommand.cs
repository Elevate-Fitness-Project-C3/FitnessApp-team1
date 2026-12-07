using MediatR;
using TrainingService.Features.Shared;

namespace TrainingService.Features.WorkoutSessionFeature.CompleteWorkoutSession.Commands
{
    public record CompleteWorkoutSessionCommand(Guid WorkoutSessionId)
        : IRequest<RequestResponse<Guid>>;
}
