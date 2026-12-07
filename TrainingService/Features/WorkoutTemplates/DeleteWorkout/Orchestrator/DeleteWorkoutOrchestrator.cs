using MediatR;
using TrainingService.Features.Shared;

namespace TrainingService.Features.WorkoutTemplates.DeleteWorkout.Orchestrator
{
    public record DeleteWorkoutOrchestrator(Guid WorkoutId) : IRequest<RequestResponse<Unit>>;
}
