namespace TrainingService.Features.WorkoutSessionFeature.Dtos
{
    public class InProgressSessionDto
    {
        public Guid WorkoutSessionId { get; set; }
        public Guid ProgramWorkoutSlotId { get; set; }
    }
}
