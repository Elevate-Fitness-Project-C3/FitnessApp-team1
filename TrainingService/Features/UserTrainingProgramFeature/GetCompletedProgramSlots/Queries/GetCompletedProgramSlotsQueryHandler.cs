using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.Shared;
using TrainingService.Features.UserTrainingProgramFeature.GetActiveTrainingProgramForUser.DTOs;

namespace TrainingService.Features.UserTrainingProgramFeature.GetCompletedProgramSlots.Queries
{
    public class GetCompletedProgramSlotsQueryHandler : IRequestHandler<GetCompletedProgramSlotsQuery, RequestResponse<List<CompletedProgramSlotDto>>>
    {
        private readonly IGenericRepository<WorkoutSession> _sessionRepo;
        public GetCompletedProgramSlotsQueryHandler(IGenericRepository<WorkoutSession> sessionRepo)
        {
            _sessionRepo = sessionRepo;
        }
        public async Task<RequestResponse<List<CompletedProgramSlotDto>>> Handle(
            GetCompletedProgramSlotsQuery request,
            CancellationToken ct)
        {
            var completedSlotIds = await _sessionRepo.GetAll()
                .Where(s =>
                    s.UserTrainingProgramId == request.AttemptId &&
                    s.Status == SessionStatus.Completed)
                .Select(s => s.ProgramWorkoutSlotId)
                .Distinct()
                .Select(slotId => new CompletedProgramSlotDto(slotId))
                .ToListAsync(ct);

            return RequestResponse<List<CompletedProgramSlotDto>>.Ok(completedSlotIds);
        }
    }
}