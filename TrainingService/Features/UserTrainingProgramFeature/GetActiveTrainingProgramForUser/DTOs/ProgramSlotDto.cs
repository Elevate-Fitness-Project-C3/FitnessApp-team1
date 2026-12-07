namespace TrainingService.Features.TrainingProgramFeature.GetActiveTrainingProgramForUser.Dtos
{
    public class ProgramSlotDto
    {
        public Guid slotId { get; set; }
        public int dayNum { get; set; }
        public int weekNum { get; set; }
        public string workoutTitle { get; set; } = null!;
        public int estimatedDurationMinutes { get; set; }
        public bool isCompleted { get; set; }
    }
}
