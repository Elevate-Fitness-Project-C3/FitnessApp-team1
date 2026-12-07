using MediatR;
using TrainingService.Features.Shared;

namespace TrainingService.Features.WorkoutSessionFeature.CreateWorkoutSession.orchestrators
{
    public record StartWorkoutSessionOrchestrator(Guid programWorkoutSlotId) : IRequest<RequestResponse<Guid>>;
    
}
