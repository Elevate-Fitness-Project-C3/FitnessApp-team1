using MediatR;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.Shared;
using Microsoft.EntityFrameworkCore;

namespace TrainingService.Features.WorkoutSessionFeature.CancelWorkoutSession.Commands
{
    public class CancelWorkoutSessionCommandHandler
        : IRequestHandler<CancelWorkoutSessionCommand, RequestResponse<Guid>>
    {
        private readonly IGenericRepository<WorkoutSession> _workoutSessionRepo;

        public CancelWorkoutSessionCommandHandler(
            IGenericRepository<WorkoutSession> workoutSessionRepo)
        {
            _workoutSessionRepo = workoutSessionRepo;
        }

        public async Task<RequestResponse<Guid>> Handle(
            CancelWorkoutSessionCommand request,
            CancellationToken ct)
        {
            var session = await _workoutSessionRepo.GetAll()
                .FirstOrDefaultAsync(
                    s => s.Id == request.WorkoutSessionId,
                    ct);

            if (session == null)
                return RequestResponse<Guid>.Fail(
                    "Workout session not found.", 404);

            // Repeated cancellation does not update the session again.
            if (session.Status == SessionStatus.Cancelled)
                return RequestResponse<Guid>.Ok(
                    session.Id,
                    "Workout session is already cancelled.");

            if (session.Status != SessionStatus.InProgress)
                return RequestResponse<Guid>.Fail(
                    "Only an in-progress session can be cancelled.");

            session.Status = SessionStatus.Cancelled;
            session.UpdatedAt = DateTime.UtcNow;

            _workoutSessionRepo.SaveInclude(
                session,
                nameof(WorkoutSession.Status),
                nameof(WorkoutSession.UpdatedAt));

            await _workoutSessionRepo.SaveChangesAsync(ct);

            return RequestResponse<Guid>.Ok(
                session.Id,
                "Workout session cancelled successfully.");
        }
    }
}
