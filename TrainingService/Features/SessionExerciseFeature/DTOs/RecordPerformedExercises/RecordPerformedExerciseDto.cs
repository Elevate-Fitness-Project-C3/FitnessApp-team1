using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;

namespace TrainingService.Features.SessionExerciseFeature.DTOs.RecordPerformedExercises
{
    public class RecordPerformedExerciseDto
    {
        public Guid Id { get; set; }
        public Guid WorkoutSessionId { get; set; }
        public Guid WorkoutExerciseId { get; set; }
        public PerformedStatus Status { get; set; }
        public int? CompletedSets { get; set; }
        public int? CompletedReps { get; set; }
        public int? DurationSeconds { get; set; }
        public decimal? WeightKg { get; set; }

    }
}
