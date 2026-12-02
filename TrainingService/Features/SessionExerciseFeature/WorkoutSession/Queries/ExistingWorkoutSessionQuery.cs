using MediatR;
using TrainingService.Features.SessionExerciseFeature.DTOs;
using TrainingService.Features.Shared;

namespace TrainingService.Features.SessionExerciseFeature.WorkoutSession.Queries
{
    public record ExistingWorkoutSessionQuery(Guid WorkoutSessionId) 
        : IRequest<RequestResponse<WorkoutSessionDto>>;
}
