using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Contracts.Events;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.Shared;

namespace TrainingService.Features.WorkoutSessionFeature.CompleteWorkoutSession.Commands
{
    public class CompleteWorkoutSessionCommandHandler
       : IRequestHandler<CompleteWorkoutSessionCommand, RequestResponse<Guid>>
    {
        private readonly IGenericRepository<WorkoutSession> _workoutSessionRepo;
        private readonly IPublishEndpoint _publishEndpoint;

        public CompleteWorkoutSessionCommandHandler( IGenericRepository<WorkoutSession> workoutSessionRepo, IPublishEndpoint publishEndpoint)
        {
            _workoutSessionRepo = workoutSessionRepo;
            _publishEndpoint = publishEndpoint;
        }
        public async Task<RequestResponse<Guid>> Handle(
    CompleteWorkoutSessionCommand request,
    CancellationToken ct)
        {
            // Get the session and only the related values needed.
            var result = await _workoutSessionRepo.GetAll()
                .Where(s => s.Id == request.WorkoutSessionId)
                .Select(s => new
                {
                    Session = s,

                    UserProgramUserId = s.UserTrainingProgram.UserId,
                    UserProgramStatus = s.UserTrainingProgram.Status,
                    TrainingProgramId = s.UserTrainingProgram.TrainingProgramId,

                    SlotProgramId = s.ProgramWorkoutSlot.ProgramId,
                    WorkoutId = s.ProgramWorkoutSlot.WorkoutId
                })
                .FirstOrDefaultAsync(ct);

            if (result == null)
            {
                return RequestResponse<Guid>.Fail(
                    "Workout session not found.",
                    404);
            }

            var session = result.Session;

            if (session.Status == SessionStatus.Completed)
            {
                return RequestResponse<Guid>.Ok(
                    session.Id,
                    "Workout session is already completed.");
            }

            if (session.Status != SessionStatus.InProgress)
            {
                return RequestResponse<Guid>.Fail(
                    "Only an in-progress session can be completed.");
            }

            // Validate that the session belongs to the correct program attempt.
            if (result.UserProgramUserId != session.UserId ||
                result.SlotProgramId != result.TrainingProgramId)
            {
                return RequestResponse<Guid>.Fail(
                    "Workout session does not belong to the selected program attempt.",
                    400);
            }

            if (result.UserProgramStatus != AttemptStatus.Active)
            {
                return RequestResponse<Guid>.Fail(
                    "Only an active training program attempt can be completed.");
            }

            var completedAt = DateTime.UtcNow;

            session.Status = SessionStatus.Completed;
            session.CompletedAt = completedAt;
            session.UpdatedAt = completedAt;

            _workoutSessionRepo.SaveInclude(
                session,
                nameof(WorkoutSession.Status),
                nameof(WorkoutSession.CompletedAt),
                nameof(WorkoutSession.UpdatedAt));

            // Publish the completion event.
            await _publishEndpoint.Publish(
                new WorkoutCompleted
                {
                    EventId = session.Id,
                    SessionId = session.Id,
                    UserId = session.UserId,
                    UserProgramId = session.UserTrainingProgramId,
                    ProgramId = result.TrainingProgramId,
                    ProgramWorkoutId = result.WorkoutId,
                    ProgramWorkoutSlotId = session.ProgramWorkoutSlotId,
                    CompletedAt = completedAt,
                    EventVersion = 1
                },
                ct);

            await _workoutSessionRepo.SaveChangesAsync(ct);

            return RequestResponse<Guid>.Ok(
                session.Id,
                "Workout session completed successfully.");
        }
    }
}
