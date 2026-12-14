using MediatR;
using TrainingService.Features.SessionExerciseFeature.DTOs.RecordPerformedExercises;
using TrainingService.Features.Shared;

namespace TrainingService.Features.SessionExerciseFeature.WorkoutSession.Queries
{
    public record ExistingWorkoutSessionQuery(Guid UserId, Guid WorkoutSessionId ) 
        : IRequest<RequestResponse<WorkoutSessionDto?>>;
}
