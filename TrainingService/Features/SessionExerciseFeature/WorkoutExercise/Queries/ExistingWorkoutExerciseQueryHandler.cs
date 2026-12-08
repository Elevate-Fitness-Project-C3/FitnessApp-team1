using TrainingService.Domain.IRepositories;
using TrainingService.Features.Shared;
using Microsoft.EntityFrameworkCore;
using TrainingService.Features.SessionExerciseFeature.DTOs.RecordPerformedExercises;

namespace TrainingService.Features.SessionExerciseFeature.WorkoutExercise.Queries
{
    public class ExistingWorkoutExerciseQueryHandler
    {
        private readonly IGenericRepository<Domain.Entities.WorkoutExercise> _workoutExerciseRepo;
        public ExistingWorkoutExerciseQueryHandler(IGenericRepository<Domain.Entities.WorkoutExercise> workoutExerciseRepo)
        {
            _workoutExerciseRepo = workoutExerciseRepo;
        }
        public async Task<RequestResponse<WorkoutExerciseDto>> Handle(ExistingWorkoutExerciseQuery request, CancellationToken ct)
        {
            var workoutExercise = await _workoutExerciseRepo.GetAll()
                .Where(we => we.Id == request.WorkoutExerciseId)
                .Select(we => new WorkoutExerciseDto
                {
                    Id = we.Id,
                    WorkoutTemplateId = we.WorkoutTemplateId,
                    TrackingType = we.Exercise.TrackingType
                })
                .FirstOrDefaultAsync(ct);

            if (workoutExercise == null)
                return RequestResponse<WorkoutExerciseDto>.Fail("Workout exercise not found.");
        
            return RequestResponse<WorkoutExerciseDto>.Ok(workoutExercise);
        }
    }
}
