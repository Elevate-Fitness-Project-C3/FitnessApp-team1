using TrainingService.Domain.Enums;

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

    public sealed record UserProfileResponse(
        Guid UserId,
        FitnessGoal PrimaryFitnessGoal,
        string? TrainingExperienceLevel,
        int? AvailableDaysPerWeek,
        bool IsOnboardingCompleted);

    // The producer uses its own goal names. Keep the wire contract separate.
    public sealed record FitnessProfileWireResponse(
        Guid UserId,
        string? PrimaryFitnessGoal,
        string? TrainingExperienceLevel,
        int? AvailableDaysPerWeek,
        bool? IsOnboardingCompleted);
}
