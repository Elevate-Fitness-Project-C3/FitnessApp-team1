namespace TrainingService.Features.SessionExerciseFeature.DTOs.RecordPerformedExercises
{
    public class ExistingSessionExerciseDto
    {
        public Guid Id { get; set; }
        public Guid WorkoutSessionId { get; set; }
        public Guid WorkoutExerciseId { get; set; }

    }
}
