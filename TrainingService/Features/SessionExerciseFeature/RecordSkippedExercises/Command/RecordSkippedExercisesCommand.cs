using MediatR;
using TrainingService.Features.SessionExerciseFeature.DTOs.RecordSkippedExercises;
using TrainingService.Features.Shared;

namespace TrainingService.Features.SessionExerciseFeature.RecordSkippedExercises.Command
{
    public record RecordSkippedExercisesCommand(
        Guid WorkoutSessionId, 
        Guid WorkoutExerciseId)
        : IRequest<RequestResponse<RecordSkippedExerciseDto>>;
}
