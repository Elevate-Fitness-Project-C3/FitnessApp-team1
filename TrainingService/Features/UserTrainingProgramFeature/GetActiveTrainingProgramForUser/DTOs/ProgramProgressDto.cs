namespace TrainingService.Features.TrainingProgramFeature.GetActiveTrainingProgramForUser.Dtos
{
    public class ProgramProgressDto
    {
        public int TotalSlots { get; set; }
        public int CompletedSlots { get; set; }
        public int CompletionPercentage { get; set; }
    }
}
