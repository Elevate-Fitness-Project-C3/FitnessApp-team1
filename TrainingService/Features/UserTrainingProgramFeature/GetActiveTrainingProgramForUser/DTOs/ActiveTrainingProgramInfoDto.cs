namespace TrainingService.Features.TrainingProgramFeature.GetActiveTrainingProgramForUser.Dtos
{
    public class ActiveTrainingProgramInfoDto
    {
        public Guid Id { get; set; }
        public Guid TrainingProgramId { get; set; }
        public string ProgramTitle { get; set; } = null!;
        public DateTime StartAt { get; set; }


    }
}
