namespace TrainingService.Features.SessionExerciseFeature.DTOs
{
    public class ExistingSessionExerciseDto
    {
        public Guid Id { get; set; }
        public Guid WorkoutSessionId { get; set; }
        public Guid WorkoutExerciseId { get; set; }

    }
}
