namespace ProgressService.ViewModels.UserAchievement
{
    public class UserAchievementViewModel
    {
        public string AchievementName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime EarnedAtUtc { get; set; }
    }
}
