namespace TrainingService.Features.TrainingProgramFeature.GetActiveTrainingProgramForUser.Dtos
{
    public class ProgramWeekDto
    {
        public int WeekNumber { get; set; }
        public List<ProgramSlotDto> Days { get; set; } = new();
    }
}
