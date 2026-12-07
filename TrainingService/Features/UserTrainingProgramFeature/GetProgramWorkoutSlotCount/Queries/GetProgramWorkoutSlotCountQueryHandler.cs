using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.Shared;

namespace TrainingService.Features.UserTrainingProgramFeature.GetProgramWorkoutSlotCount.Queries
{
    public class GetProgramWorkoutSlotCountQueryHandler : IRequestHandler<GetProgramWorkoutSlotCountQuery, RequestResponse<int>>
    {
        private readonly IGenericRepository<ProgramWorkoutSlot> _slotRepo;

        public GetProgramWorkoutSlotCountQueryHandler(
            IGenericRepository<ProgramWorkoutSlot> slotRepo)
        {
            _slotRepo = slotRepo;
        }

        public async Task<RequestResponse<int>> Handle(
            GetProgramWorkoutSlotCountQuery request,
            CancellationToken ct)
        {
            var totalSlots = await _slotRepo.GetAll()
                .CountAsync(s => s.ProgramId == request.ProgramId, ct);

            return RequestResponse<int>.Ok(totalSlots);
        }
    }
}
