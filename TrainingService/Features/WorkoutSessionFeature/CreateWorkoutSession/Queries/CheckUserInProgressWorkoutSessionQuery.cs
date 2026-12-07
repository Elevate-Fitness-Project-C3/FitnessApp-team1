using MediatR;
using TrainingService.Features.Shared;
using TrainingService.Features.WorkoutSessionFeature.Dtos;

namespace TrainingService.Features.WorkoutSessionFeature.CreateWorkoutSession.Queries
{
    public record CheckUserInProgressWorkoutSessionQuery(Guid UserId, Guid WorkoutsSlotId) 
        : IRequest<RequestResponse<InProgressSessionDto>>;
}
