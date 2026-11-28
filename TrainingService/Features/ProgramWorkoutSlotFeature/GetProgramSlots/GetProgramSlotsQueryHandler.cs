using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.Shared;
using TrainingService.Features.TrainingProgramFeature.GetActiveTrainingProgramForUser.Dtos;

namespace TrainingService.Features.ProgramWorkoutSlotFeature.GetProgramSlots
{
    public class GetProgramSlotsQueryHandler:IRequestHandler<GetProgramSlotsQuery, RequestResponse<List<ProgramSlotDto>>>
    {
        private readonly IGenericRepository<ProgramWorkoutSlot> _slotRepo;
        public GetProgramSlotsQueryHandler(IGenericRepository<ProgramWorkoutSlot> slotRepo)
        {
            _slotRepo = slotRepo;
        }
        public async Task<RequestResponse<List<ProgramSlotDto>>>Handle(GetProgramSlotsQuery request, CancellationToken ct)
        {
            var slots = await _slotRepo.GetAll()
                .Where(s => s.ProgramId == request.programId)
                .OrderBy(s=>s.WeekNumber)
                .ThenBy(s=>s.DayNumber)
                .Select(s => new ProgramSlotDto
                {
                    slotId = s.Id,
                    dayNum = s.DayNumber,
                    weekNum = s.WeekNumber,
                    workoutTitle = s.WorkoutTemplate.Title,
                    estimatedDurationMinutes = s.WorkoutTemplate.EstimatedDurationMinutes
                }).ToListAsync(ct);
           

            return RequestResponse<List<ProgramSlotDto>>.Ok(slots);
        }
    }
}
