using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.Shared;
using TrainingService.Features.WorkoutSessionFeature.Dtos;
using static System.Collections.Specialized.BitVector32;

namespace TrainingService.Features.WorkoutSessionFeature.CreateWorkoutSession.Queries
{
    public class CheckUserInProgressWorkoutSessionQueryHandler:IRequestHandler<CheckUserInProgressWorkoutSessionQuery, RequestResponse<InProgressSessionDto>>
    {
        private readonly IGenericRepository<WorkoutSession> _workoutSessionRepo;
        public CheckUserInProgressWorkoutSessionQueryHandler(IGenericRepository<WorkoutSession> workoutSessionRepo)
        => _workoutSessionRepo = workoutSessionRepo;
        
        public async Task<RequestResponse<InProgressSessionDto>> Handle(CheckUserInProgressWorkoutSessionQuery request, CancellationToken ct)
        {
            var inProgressWorkoutSession = await _workoutSessionRepo.GetAll()
                .Where(w =>
                    w.UserId == request.UserId &&
                    w.ProgramWorkoutSlotId == request.WorkoutsSlotId &&
                    w.Status == SessionStatus.InProgress)
                .Select(w => new InProgressSessionDto
                {
                    WorkoutSessionId = w.Id,
                    ProgramWorkoutSlotId = w.ProgramWorkoutSlotId
                })
                .FirstOrDefaultAsync(ct);

            if (inProgressWorkoutSession == null)
                return RequestResponse<InProgressSessionDto>.Fail(
                    "No in-progress workout session found.");

            return inProgressWorkoutSession != null ? RequestResponse<InProgressSessionDto>.Ok(inProgressWorkoutSession) : RequestResponse<InProgressSessionDto>.Fail("No in-progress workout session found.");
        }
    }
}
