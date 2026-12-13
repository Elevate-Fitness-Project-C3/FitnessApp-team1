using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Contracts;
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
            var session = await _workoutSessionRepo.GetAll()
                .Where(s => s.Id == request.WorkoutSessionId)
                .Select(s => new
                {
                    Id = s.Id,
                    UserId = s.UserId,
                    UserProgramUserId = s.UserTrainingProgram.UserId,
                    UserProgramStatus = s.UserTrainingProgram.Status,
                    TrainingProgramId = s.UserTrainingProgram.TrainingProgramId,
                    ProgramWorkoutSlotId = s.ProgramWorkoutSlotId,
                    SlotProgramId = s.ProgramWorkoutSlot.ProgramId,
                    Status = s.Status
                })
                .FirstOrDefaultAsync(ct);
      

            if (session == null)
                return RequestResponse<Guid>.Fail(
                    "Workout session not found.", 404);
            
            if (session.Status == SessionStatus.Completed)
                return RequestResponse<Guid>.Ok(
                    session.Id, "Workout session is already completed.");

            if (session.Status != SessionStatus.InProgress)
                return RequestResponse<Guid>.Fail(
                    "Only an in-progress session can be completed.");

            // Validate that the session belongs to the correct program attempt.
            if (session.UserProgramUserId != session.UserId || 
                session.SlotProgramId != session.TrainingProgramId)
                return RequestResponse<Guid>.Fail(
                    "Workout session does not belong to the selected program attempt.", 400);

            if (session.UserProgramStatus != AttemptStatus.Active)
                return RequestResponse<Guid>.Fail(
                    "Only an active training program attempt can be completed.");

            if (session.Id == Guid.Empty || 
                session.UserId == Guid.Empty ||
                session.TrainingProgramId == Guid.Empty ||
                session.ProgramWorkoutSlotId == Guid.Empty)
                return RequestResponse<Guid>.Fail("Workout session has invalid identiries. The completion event cannot be published.", 400);

            var completedAt = DateTime.UtcNow;

            var workoutSession = new WorkoutSession
            {
                Id = session.Id,
                Status = SessionStatus.Completed,
                CompletedAt = completedAt,
                UpdatedAt = completedAt
            };

            _workoutSessionRepo.SaveInclude(
                workoutSession,
                nameof(WorkoutSession.Status),
                nameof(WorkoutSession.CompletedAt),
                nameof(WorkoutSession.UpdatedAt));

            // Publish the completion event.
            await _publishEndpoint.Publish(
                new WorkoutCompletedMessage
                {
                    WorkoutSessionId = session.Id,
                    UserId= session.UserId,
                    TrainingProgramId = session.TrainingProgramId,
                    ProgramWorkoutSlotId= session.ProgramWorkoutSlotId,
                    CompletedAtUtc = completedAt,
                    Version = 1
                },
                ct);

            await _workoutSessionRepo.SaveChangesAsync(ct);

            return RequestResponse<Guid>.Ok(
                session.Id,
                "Workout session completed successfully.");
        }
    }
}
