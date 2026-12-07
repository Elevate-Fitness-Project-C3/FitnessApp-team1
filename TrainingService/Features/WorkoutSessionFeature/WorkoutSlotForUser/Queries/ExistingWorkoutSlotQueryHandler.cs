using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.Shared;
using TrainingService.Features.WorkoutSessionFeature.Dtos;

namespace TrainingService.Features.WorkoutSessionFeature.WorkoutSlotForUser.Queries
{
    public class ExistingWorkoutSlotQueryHandler:IRequestHandler<ExistingWorkoutSlotQuery, RequestResponse<WorkoutSlotDto>>
    {
        private readonly IGenericRepository<ProgramWorkoutSlot> _SlotRepo;
        public ExistingWorkoutSlotQueryHandler(IGenericRepository<ProgramWorkoutSlot> slotRepo)
        => _SlotRepo = slotRepo;
        public async Task<RequestResponse<WorkoutSlotDto>> Handle(ExistingWorkoutSlotQuery request, CancellationToken ct)
        {
            var existingWorkoutSlot = await _SlotRepo.GetAll()
                .Where(p => p.Id == request.ProgramWorkoutSlotId)
                .Select(p=>new WorkoutSlotDto
                {
                    ProgramId = p.ProgramId

                })
                .FirstOrDefaultAsync(ct);

            if (existingWorkoutSlot == null)
                return RequestResponse<WorkoutSlotDto>.Fail("The requested Program Workout Slot does not exist.");
            
            return RequestResponse<WorkoutSlotDto>.Ok(existingWorkoutSlot);
        }
    }
}
