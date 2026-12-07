using TrainingService.Domain.Enums;

namespace TrainingService.Features.SessionExerciseFeature.DTOs.RecordSkippedExercises
{
    public class RecordSkippedExerciseDto
    {
        public Guid SessionExerciseId { get; set; }
        public Guid WorkoutSessionId { get; set; }
        public Guid WorkoutExerciseId { get; set; }
        public PerformedStatus Status { get; set; }

    }
}
