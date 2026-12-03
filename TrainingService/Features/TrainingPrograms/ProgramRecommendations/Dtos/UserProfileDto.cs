using System.Text.Json.Serialization;
using TrainingService.Domain.Enums;

namespace TrainingService.Features.TrainingPrograms.ProgramRecommendations.Dtos
{
    public record UserProfileDto(
        Guid UserId,
        [property: JsonPropertyName("primaryFitnessGoal")]
        FitnessGoal PrimaryFitnessGoal,
        string? TrainingExperienceLevel,
        byte? AvailableDaysPerWeek,
        bool IsOnboardingCompleted
    );
}
