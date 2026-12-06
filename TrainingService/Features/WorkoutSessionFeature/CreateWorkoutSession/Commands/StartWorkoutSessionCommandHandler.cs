using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.Shared;

namespace TrainingService.Features.WorkoutSessionFeature.CreateWorkoutSession.Commands
{
    public class StartWorkoutSessionCommandHandler : IRequestHandler<StartWorkoutSessionCommand, RequestResponse<Guid>>
    {
        private readonly IGenericRepository<WorkoutSession> _workoutSessionRepo;
        public StartWorkoutSessionCommandHandler(IGenericRepository<WorkoutSession> workoutSessionRepo)
        => _workoutSessionRepo = workoutSessionRepo;
        public async Task<RequestResponse<Guid>> Handle(StartWorkoutSessionCommand request, CancellationToken ct)
        {
            var existingSession = await _workoutSessionRepo.GetAll()
                .FirstOrDefaultAsync(
                    x => x.UserId == request.UserId &&
                         x.Status == SessionStatus.InProgress,
                    ct);

            if (existingSession != null)
            {
                return RequestResponse<Guid>.Ok(
                    existingSession.Id,
                    "An active workout session already exists.");
            }

            var newWorkoutSession = new WorkoutSession
            {
                UserId = request.UserId,
                UserTrainingProgramId = request.TrainingProgramId,
                ProgramWorkoutSlotId = request.ProgramWorkoutSlotId,
                Status = SessionStatus.InProgress,
                StartedAt = DateTime.UtcNow
            };

            _workoutSessionRepo.Add(newWorkoutSession);
            await _workoutSessionRepo.SaveChangesAsync(ct);

            return RequestResponse<Guid>.Ok(
                newWorkoutSession.Id,
                "Workout session started successfully.");
        }
    }
}