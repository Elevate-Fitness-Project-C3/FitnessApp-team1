using MediatR;
using TrainingService.Features.Shared;
using TrainingService.Features.TrainingProgramFeature.GetActiveTrainingProgramForUser.Dtos;

namespace TrainingService.Features.ProgramWorkoutSlotFeature.GetProgramSlots
{
    public record GetProgramSlotsQuery(Guid programId) : IRequest<RequestResponse<List<ProgramSlotDto>>>;
}
