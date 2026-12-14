using MediatR;
using TrainingService.Features.Shared;

namespace TrainingService.Features.WorkoutSessionFeature.CreateWorkoutSession.orchestrators
{
    public record StartWorkoutSessionOrchestrator(Guid ProgramWorkoutSlotId, Guid UserId) : IRequest<RequestResponse<Guid>>;
}
