using MediatR;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.Shared;
using Microsoft.EntityFrameworkCore;

namespace TrainingService.Features.WorkoutSessionFeature.CompleteWorkoutSession.Commands
{
    public class CompleteWorkoutSessionCommandHandler
       : IRequestHandler<CompleteWorkoutSessionCommand, RequestResponse<Guid>>
    {
        private readonly IGenericRepository<WorkoutSession> _workoutSessionRepo;

        public CompleteWorkoutSessionCommandHandler(
            IGenericRepository<WorkoutSession> workoutSessionRepo)
        =>    _workoutSessionRepo = workoutSessionRepo;
        

        public async Task<RequestResponse<Guid>> Handle(
            CompleteWorkoutSessionCommand request,
            CancellationToken ct)
        {
            var session = await _workoutSessionRepo.GetAll()
                .FirstOrDefaultAsync(
                    s => s.Id == request.WorkoutSessionId,
                    ct);

            if (session == null)
                return RequestResponse<Guid>.Fail(
                    "Workout session not found.", 404);

            // Idempotency: do not update an already completed session.
            if (session.Status == SessionStatus.Completed)
                return RequestResponse<Guid>.Ok(
                    session.Id,
                    "Workout session is already completed.");

            if (session.Status != SessionStatus.InProgress)
                return RequestResponse<Guid>.Fail(
                    "Only an in-progress session can be completed.");

            session.Status = SessionStatus.Completed;
            session.CompletedAt = DateTime.UtcNow;
            session.UpdatedAt = DateTime.UtcNow;

            _workoutSessionRepo.SaveInclude(
                session,
                nameof(WorkoutSession.Status),
                nameof(WorkoutSession.CompletedAt),
                nameof(WorkoutSession.UpdatedAt));

            await _workoutSessionRepo.SaveChangesAsync(ct);

            return RequestResponse<Guid>.Ok(
                session.Id,
                "Workout session completed successfully.");
        }
    }
}
