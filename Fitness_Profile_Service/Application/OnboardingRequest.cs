using System.Text.Json;
using FitnessProfileService.Domain.Enums;

namespace FitnessProfileService.Application;


public sealed record OnboardingRequest(
    JsonElement? Gender,
    JsonElement? DateOfBirth,
    JsonElement? FitnessGoal,
    JsonElement? PhysicalActivityLevel,
    JsonElement? HeightCm,
    JsonElement? WeightKg,
    JsonElement? TrainingExperienceLevel = null,
    JsonElement? AvailableDaysPerWeek = null)
{

    public JsonElement? PrimaryFitnessGoal { get; init; }
}

public sealed record OnboardingDetails(
    Gender Gender,
    DateOnly DateOfBirth,
    FitnessGoal FitnessGoal,
    PhysicalActivityLevel PhysicalActivityLevel,
    decimal HeightCm,
    decimal WeightKg,
    string? TrainingExperienceLevel,
    byte? AvailableDaysPerWeek);

public sealed record MeasurementRequest(decimal? HeightCm, decimal? WeightKg);

public sealed record UpdateProfileRequest(
    JsonElement? Gender,
    JsonElement? DateOfBirth,
    JsonElement? PrimaryFitnessGoal,
    JsonElement? PhysicalActivityLevel);
