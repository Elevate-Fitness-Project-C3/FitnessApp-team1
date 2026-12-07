using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.SessionExerciseFeature.DTOs.RecordPerformedExercises;
using TrainingService.Features.Shared;

namespace TrainingService.Features.SessionExerciseFeature.WorkoutSession.Queries
{
    public class ExistingWorkoutSessionQueryHandler:IRequestHandler<ExistingWorkoutSessionQuery,RequestResponse<WorkoutSessionDto>>
    {
        private readonly IGenericRepository<Domain.Entities.WorkoutSession> _workoutSessionRepo;
        public ExistingWorkoutSessionQueryHandler(IGenericRepository<Domain.Entities.WorkoutSession> workoutSessionRepo)
        {
            _workoutSessionRepo = workoutSessionRepo;
        }
        public async Task<RequestResponse<WorkoutSessionDto>> Handle(ExistingWorkoutSessionQuery request, CancellationToken ct)
        {
            var session = await _workoutSessionRepo.GetAll()
                 .Where(s => s.Id == request.WorkoutSessionId)
                 .Select(s => new WorkoutSessionDto
                 {
                     Id = s.Id,
                     UserId = s.UserId,
                     UserTrainingProgramId = s.UserTrainingProgramId,
                     ProgramWorkoutSlotId = s.ProgramWorkoutSlotId,
                     ProgramId = s.UserTrainingProgram.TrainingProgramId,
                     SlotProgramId = s.ProgramWorkoutSlot.ProgramId,
                     WorkoutId = s.ProgramWorkoutSlot.WorkoutId,
                     Status = s.Status
                 })
                 .FirstOrDefaultAsync(ct);

            if (session == null)
                return RequestResponse<WorkoutSessionDto>.Fail("Workout session not found.",404);
        
            return RequestResponse<WorkoutSessionDto>.Ok(session);
        }
    }
}
