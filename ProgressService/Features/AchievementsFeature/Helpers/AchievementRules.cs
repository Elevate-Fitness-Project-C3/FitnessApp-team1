namespace ProgressService.Features.AchievementsFeature.Helpers
{
    public static class AchievementRules
    {
        public static bool IsSatisfied(string ruleCode, int totalWorkouts, int longestStreakWeeks) => ruleCode switch
        {
            "FIRST_WORKOUT" => totalWorkouts >= 1,
            "GETTING_STARTED" => totalWorkouts >= 5,
            "CONSISTENCY" => totalWorkouts >= 10,
            "WEEKLY_WARRIOR" => longestStreakWeeks >= 4,
            _ => false
        };
    }
}
