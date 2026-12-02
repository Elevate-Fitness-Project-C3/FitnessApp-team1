using MediatR;
using TrainingService.Features.SessionExerciseFeature.DTOs;
using TrainingService.Features.Shared;

namespace TrainingService.Features.SessionExerciseFeature.WorkoutExercise.Queries
{
    public record ExistingWorkoutExerciseQuery(
        Guid WorkoutExerciseId
    ) : IRequest<RequestResponse<WorkoutExerciseDto>>;
}
