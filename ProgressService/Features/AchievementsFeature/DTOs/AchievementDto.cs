namespace ProgressService.Features.AchievementsFeature.DTOs
{
    public class AchievementDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string RuleCode { get; set; } = string.Empty;
    }
}
