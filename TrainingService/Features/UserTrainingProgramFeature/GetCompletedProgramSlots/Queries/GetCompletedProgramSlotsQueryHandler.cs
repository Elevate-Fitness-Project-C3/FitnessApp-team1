using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.Shared;

namespace TrainingService.Features.UserTrainingProgramFeature.GetCompletedProgramSlots.Queries
{
    public class GetCompletedProgramSlotsQueryHandler : IRequestHandler<GetCompletedProgramSlotsQuery, RequestResponse<List<Guid>>>
    {
        private readonly IGenericRepository<WorkoutSession> _sessionRepo;
        public GetCompletedProgramSlotsQueryHandler(IGenericRepository<WorkoutSession> sessionRepo)
        {
            _sessionRepo = sessionRepo;
        }
        public async Task<RequestResponse<List<Guid>>> Handle(
            GetCompletedProgramSlotsQuery request,
            CancellationToken ct)
        {
            var completedSlotIds = await _sessionRepo.GetAll()
                .Where(s =>
                    s.UserTrainingProgramId == request.AttemptId &&
                    s.Status == SessionStatus.Completed)
                .Select(s => s.ProgramWorkoutSlotId)
                .Distinct()
                .ToListAsync(ct);

            return RequestResponse<List<Guid>>.Ok(completedSlotIds);
        }
    }
}