using MediatR;
using TrainingService.Features.Shared;

namespace TrainingService.Features.WorkoutExercises.UpdateWorkoutExercise.Orchestrator
{
    public record UpdateWorkoutExerciseOrchestrator(
        Guid WorkoutExerciseId,
        int OrderIndex,
        int? TargetSets,
        int? TargetReps,
        int? TargetDurationSeconds
    ) : IRequest<RequestResponse<Unit>>;
}
