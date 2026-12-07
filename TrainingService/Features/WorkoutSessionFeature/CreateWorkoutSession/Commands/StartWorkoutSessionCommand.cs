using MediatR;
using TrainingService.Features.Shared;

namespace TrainingService.Features.WorkoutSessionFeature.CreateWorkoutSession.Commands
{
    public record StartWorkoutSessionCommand(Guid UserId, Guid TrainingProgramId, Guid ProgramWorkoutSlotId) : IRequest<RequestResponse<Guid>>;
}
