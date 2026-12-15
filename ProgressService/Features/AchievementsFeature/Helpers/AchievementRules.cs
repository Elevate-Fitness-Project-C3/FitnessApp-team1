namespace ProgressService.Features.AchievementsFeature.Helpers
{
    public static class AchievementRules
    {
        public static bool IsSatisfied(string ruleCode, int totalWorkouts, int longestStreakWeeks) => ruleCode switch
        {
            AchievementCodes.FirstWorkout => totalWorkouts >= 1,
            AchievementCodes.GettingStarted => totalWorkouts >= 5,
            AchievementCodes.Consistency => totalWorkouts >= 10,
            AchievementCodes.WeeklyWarrior => longestStreakWeeks >= 4,
            _ => false
        };
    }
}
