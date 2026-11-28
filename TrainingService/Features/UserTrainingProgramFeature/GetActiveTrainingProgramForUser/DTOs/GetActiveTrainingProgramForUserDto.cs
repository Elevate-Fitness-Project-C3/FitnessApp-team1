using TrainingService.Features.TrainingProgramFeature.GetActiveTrainingProgramForUser.Dtos;

namespace TrainingService.Features.TrainingProgramFeature.GetActiveTrainingProgramForUser
{
    public class GetActiveTrainingProgramForUserDto
    {
        public Guid Id { get; set; }
        public Guid TrainingProgramId { get; set; }
        public string ProgramTitle { get; set; } = null!;
        public DateTime StartAt { get; set; }

        public ProgramProgressDto Progress { get; set; } = new();
        public ProgramSlotDto? NextSuggestedWorkout { get; set; }
        public List<ProgramWeekDto> Weeks { get; set; } = new();
    }
}
