using MediatR;
using TrainingService.Domain.Enums;
using TrainingService.Features.SessionExerciseFeature.DTOs.RecordSkippedExercises;
using TrainingService.Features.Shared;

namespace TrainingService.Features.SessionExerciseFeature.RecordSkippedExercises.Orchestrator
{
    public record RecordSkippedExerciseOrchestrator(
        Guid UserId,
        Guid WorkoutSessionId, 
        Guid WorkoutExerciseId
        )
        :IRequest<RequestResponse<RecordSkippedExerciseDto>>;
}
