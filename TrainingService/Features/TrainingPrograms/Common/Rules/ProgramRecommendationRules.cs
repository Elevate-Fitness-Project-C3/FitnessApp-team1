using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Features.TrainingPrograms.ProgramRecommendations.Dtos;

namespace TrainingService.Features.TrainingPrograms.Common.Rules
{
    public static class ProgramRecommendationRules
    {
        public static (int Score, List<string> Warnings) Calculate(TrainingProgram program, UserProfileDto userProfile)
        {
            var warnings = new List<string>();
            var score = 0;
            if (program.Goal == userProfile.PrimaryFitnessGoal)
                score += 50;
            else
                warnings.Add($"Program goal is {program.Goal}, but your goal is {userProfile.PrimaryFitnessGoal}.");

            if (Enum.TryParse<ExperienceLevel>(userProfile.TrainingExperienceLevel, true, out var userLevel))
            {
                if (program.RequiredLevel == userLevel)
                    score += 30;
                else if (program.RequiredLevel < userLevel) 
                {
                    score += 15;
                    warnings.Add($"Program level is {program.RequiredLevel}, which is easier than your level {userLevel}.");
                }
                else 
                    warnings.Add($"Program requires {program.RequiredLevel} level, but you are {userLevel}.");
                
            }
            else
                warnings.Add($"Your training experience level is not set or invalid.");
          

            if (userProfile.AvailableDaysPerWeek.HasValue)
            {
                if (program.DaysPerWeek <= userProfile.AvailableDaysPerWeek.Value)
                    score += 20;
                else
                    warnings.Add($"Program requires {program.DaysPerWeek} days, but you only have {userProfile.AvailableDaysPerWeek} available.");
            }
            else

                warnings.Add("Your available days per week are not set.");

            return (score, warnings);
        }
    }
}