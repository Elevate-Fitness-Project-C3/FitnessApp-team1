using TrainingService.Domain.Enums;
using TrainingService.Features.TrainingPrograms.ProgramRecommendations.Dtos;

namespace TrainingService.Features.TrainingPrograms.Common.Rules;

public static class ProgramRecommendationRules
{
    // بنبعت الـ 3 قيم كـ Parameters مباشرة
    public static (int Score, List<string> Warnings) Calculate(
        FitnessGoal programGoal,
        ExperienceLevel programLevel,
        int programDaysPerWeek,
        UserProfileDto userProfile)
    {
        var warnings = new List<string>();
        var score = 0;

        //goal
        if (programGoal == userProfile.PrimaryFitnessGoal)
            score += 50;
        else
            warnings.Add($"Program goal is {programGoal}, but your goal is {userProfile.PrimaryFitnessGoal}.");

        //level
        if (programLevel.ToString().Equals(userProfile.TrainingExperienceLevel, StringComparison.OrdinalIgnoreCase))
            score += 30;
        else if (programLevel == ExperienceLevel.Beginner &&
                 userProfile.TrainingExperienceLevel?.Equals("Intermediate", StringComparison.OrdinalIgnoreCase) == true)
        {
            score += 15;
            warnings.Add($"Program level is {programLevel}, which is easier than your level {userProfile.TrainingExperienceLevel}.");
        }
        else if (programLevel == ExperienceLevel.Advanced &&
                 userProfile.TrainingExperienceLevel?.Equals("Beginner", StringComparison.OrdinalIgnoreCase) == true)
            warnings.Add($"Program requires {programLevel} level, but you are {userProfile.TrainingExperienceLevel}.");

        //dayperweek
        if (userProfile.AvailableDaysPerWeek.HasValue)
        {
            if (programDaysPerWeek <= userProfile.AvailableDaysPerWeek.Value)
                score += 20;
            else
                warnings.Add($"Program requires {programDaysPerWeek} days, but you only have {userProfile.AvailableDaysPerWeek} available.");
        }
        else
            warnings.Add("Your available days per week are not set.");

        return (score, warnings);
    }
}