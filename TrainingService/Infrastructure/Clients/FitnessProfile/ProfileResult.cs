using System.Text.Json.Serialization;
using TrainingService.Domain.Enums;
using TrainingService.Features.TrainingPrograms.ProgramRecommendations.Dtos;

namespace TrainingService.Infrastructure.Clients.FitnessProfile
{
    public class ProfileResult
    {
        public bool IsSuccess { get; init; }
        public bool IsNotFound { get; init; }
        public bool IsIncomplete { get; init; }
        public bool IsServiceUnavailable { get; init; }
        public UserProfileResponse? Data { get; init; }

        public static ProfileResult Success(UserProfileResponse data) => new() { IsSuccess = true, Data = data };
        public static ProfileResult NotFound() => new() { IsNotFound = true };
        public static ProfileResult Incomplete() => new() { IsIncomplete = true };
        public static ProfileResult ServiceUnavailable() => new() { IsServiceUnavailable = true };
    }

    public class UserProfileResponse
    {
        public Guid UserId { get; init; }
        [property: JsonPropertyName("primaryFitnessGoal")]
        [property: JsonConverter(typeof(JsonStringEnumConverter))]
        public FitnessGoal PrimaryFitnessGoal { get; init; }
        public string? TrainingExperienceLevel { get; init; }
        public int? AvailableDaysPerWeek { get; init; }
        public bool IsOnboardingCompleted { get; init; }
    }


}
