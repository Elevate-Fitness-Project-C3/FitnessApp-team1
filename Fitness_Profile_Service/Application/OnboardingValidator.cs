using System.Globalization;
using FitnessProfileService.Domain;

namespace FitnessProfileService.Application;

public sealed record ValidationResult(string? Code, string? Detail)
{
    public bool IsValid => Code is null;

    public static ValidationResult Ok() => new(null, null);

    public static ValidationResult Fail(string code, string detail) => new(code, detail);
}

public static class OnboardingValidator
{
    public static ValidationResult Validate(OnboardingRequest request, DateOnly todayUtc)
    {
        if (!Enum.IsDefined(request.Gender))
            return ValidationResult.Fail("gender_invalid", "Gender must be Male or Female.");

        if (!Enum.IsDefined(request.FitnessGoal))
            return ValidationResult.Fail("fitness_goal_invalid", "FitnessGoal is not valid.");

        if (!Enum.IsDefined(request.PhysicalActivityLevel))
            return ValidationResult.Fail("activity_level_invalid", "PhysicalActivityLevel is not valid.");

        if (request.DateOfBirth == default || request.DateOfBirth > todayUtc)
            return ValidationResult.Fail("date_of_birth_invalid", "DateOfBirth must be a valid past date.");

        var age = AgeCalculator.AgeOn(request.DateOfBirth, todayUtc);
        if (age < ProfileRules.MinAgeYears || age > ProfileRules.MaxAgeYears)
            return ValidationResult.Fail(
                "age_out_of_range",
                $"Age must be between {ProfileRules.MinAgeYears} and {ProfileRules.MaxAgeYears} years.");

        var measurement = ValidateMeasurement(request.HeightCm, request.WeightKg);
        if (!measurement.IsValid)
            return measurement;

        if (request.TrainingExperienceLevel is { Length: > ProfileRules.MaxTrainingExperienceLength })
        {
            return ValidationResult.Fail(
                "training_experience_too_long",
                $"TrainingExperienceLevel cannot exceed {ProfileRules.MaxTrainingExperienceLength} characters.");
        }

        if (request.AvailableDaysPerWeek is < ProfileRules.MinAvailableDaysPerWeek or > ProfileRules.MaxAvailableDaysPerWeek)
        {
            return ValidationResult.Fail(
                "available_days_out_of_range",
                $"AvailableDaysPerWeek must be between {ProfileRules.MinAvailableDaysPerWeek} and {ProfileRules.MaxAvailableDaysPerWeek}.");
        }

        return ValidationResult.Ok();
    }

    public static ValidationResult ValidateMeasurement(decimal heightCm, decimal weightKg)
    {
        if (heightCm < ProfileRules.MinHeightCm || heightCm > ProfileRules.MaxHeightCm)
            return ValidationResult.Fail(
                "height_out_of_range",
                $"HeightCm must be between {ProfileRules.MinHeightCm} and {ProfileRules.MaxHeightCm}.");

        if (weightKg < ProfileRules.MinWeightKg || weightKg > ProfileRules.MaxWeightKg)
            return ValidationResult.Fail(
                "weight_out_of_range",
                $"WeightKg must be between {ProfileRules.MinWeightKg} and {ProfileRules.MaxWeightKg}.");

        if (HasTooManyDecimals(heightCm) || HasTooManyDecimals(weightKg))
            return ValidationResult.Fail(
                "too_many_decimals",
                $"HeightCm and WeightKg allow at most {ProfileRules.MaxDecimals} decimal place(s).");

        return ValidationResult.Ok();
    }

    internal static bool ParseEnum<TEnum>(string? raw, out TEnum value, out string? error)
        where TEnum : struct, Enum
    {
        value = default;
        error = null;

        if (string.IsNullOrWhiteSpace(raw))
        {
            error = $"{typeof(TEnum).Name} is required.";
            return false;
        }

        var trimmed = raw.Trim();
        var name = Enum.GetNames<TEnum>()
            .FirstOrDefault(candidate => string.Equals(candidate, trimmed, StringComparison.OrdinalIgnoreCase));

        if (name is null || !Enum.TryParse(name, ignoreCase: false, out value) || !Enum.IsDefined(value))
        {
            error = $"{typeof(TEnum).Name} must be one of: {string.Join(", ", Enum.GetNames<TEnum>())}.";
            return false;
        }

        return true;
    }

    internal static ValidationResult CheckDateOfBirth(DateOnly dateOfBirth, DateOnly todayUtc)
    {
        if (dateOfBirth == default)
            return ValidationResult.Fail("date_of_birth_invalid", "DateOfBirth must be a valid past date.");

        if (dateOfBirth > todayUtc)
            return ValidationResult.Fail("date_of_birth_invalid", "DateOfBirth cannot be in the future.");

        var age = AgeCalculator.AgeOn(dateOfBirth, todayUtc);
        if (age < ProfileRules.MinAgeYears || age > ProfileRules.MaxAgeYears)
        {
            return ValidationResult.Fail(
                "age_out_of_range",
                $"Age must be between {ProfileRules.MinAgeYears} and {ProfileRules.MaxAgeYears} years.");
        }

        return ValidationResult.Ok();
    }

    internal static bool TryParseDateOfBirth(
        string? raw,
        DateOnly todayUtc,
        out DateOnly dateOfBirth,
        out string? error)
    {
        dateOfBirth = default;
        error = null;

        if (string.IsNullOrWhiteSpace(raw))
        {
            error = "DateOfBirth is required.";
            return false;
        }

        if (!DateOnly.TryParseExact(
                raw.Trim(),
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out dateOfBirth))
        {
            error = "DateOfBirth must use the yyyy-MM-dd format.";
            return false;
        }

        var validation = CheckDateOfBirth(dateOfBirth, todayUtc);
        if (!validation.IsValid)
        {
            error = validation.Detail;
            return false;
        }

        return true;
    }

    internal static ValidationResult CheckMeasure(decimal? heightCm, decimal? weightKg)
    {
        var height = CheckHeight(heightCm);
        if (!height.IsValid)
            return height;

        return CheckWeight(weightKg);
    }

    internal static ValidationResult CheckHeight(decimal? heightCm)
    {
        if (heightCm is null)
            return ValidationResult.Fail("height_required", "HeightCm is required.");

        if (heightCm < ProfileRules.MinHeightCm || heightCm > ProfileRules.MaxHeightCm)
        {
            return ValidationResult.Fail(
                "height_out_of_range",
                $"HeightCm must be between {ProfileRules.MinHeightCm} and {ProfileRules.MaxHeightCm}.");
        }

        if (HasTooManyDecimals(heightCm.Value))
        {
            return ValidationResult.Fail(
                "too_many_decimals",
                $"HeightCm allows at most {ProfileRules.MaxDecimals} decimal place(s).");
        }

        return ValidationResult.Ok();
    }

    internal static ValidationResult CheckWeight(decimal? weightKg)
    {
        if (weightKg is null)
            return ValidationResult.Fail("weight_required", "WeightKg is required.");

        if (weightKg < ProfileRules.MinWeightKg || weightKg > ProfileRules.MaxWeightKg)
        {
            return ValidationResult.Fail(
                "weight_out_of_range",
                $"WeightKg must be between {ProfileRules.MinWeightKg} and {ProfileRules.MaxWeightKg}.");
        }

        if (HasTooManyDecimals(weightKg.Value))
        {
            return ValidationResult.Fail(
                "too_many_decimals",
                $"WeightKg allows at most {ProfileRules.MaxDecimals} decimal place(s).");
        }

        return ValidationResult.Ok();
    }

    private static bool HasTooManyDecimals(decimal value)
        => decimal.Round(value, ProfileRules.MaxDecimals) != value;
}
