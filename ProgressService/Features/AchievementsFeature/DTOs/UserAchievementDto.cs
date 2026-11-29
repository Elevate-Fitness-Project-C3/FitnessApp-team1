namespace ProgressService.Features.AchievementsFeature.DTOs
{
    public class UserAchievementDto
    {
        public string AchievementName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime EarnedAtUtc { get; set; }
    }
}
