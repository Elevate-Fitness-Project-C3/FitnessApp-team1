using System.Globalization;
using System.Text.Json;
using FitnessProfileService.Domain;
using FitnessProfileService.Domain.Enums;

namespace FitnessProfileService.Application;

public sealed record ValidationResult(string? Code, string? Detail)
{
    public bool IsValid => Code is null;

    public static ValidationResult Ok() => new(null, null);

    public static ValidationResult Fail(string code, string detail) => new(code, detail);
}

public static class OnboardingValidator
{


    public static bool TryParse(
        OnboardingRequest request,
        DateOnly todayUtc,
        out OnboardingDetails details,
        out Dictionary<string, string[]> errors)
    {
        details = null!;
        errors = [];

        var gender = ReadEnum<Gender>(request.Gender, "gender", required: true, errors);
        var fitnessGoal = ReadEnum<FitnessGoal>(
            request.PrimaryFitnessGoal ?? request.FitnessGoal,
            "fitnessGoal",
            required: true,
            errors);
        var physicalActivityLevel = ReadEnum<PhysicalActivityLevel>(
            request.PhysicalActivityLevel,
            "physicalActivityLevel",
            required: true,
            errors);

        var dateOfBirth = ReadDateOfBirth(request.DateOfBirth, todayUtc, errors);
        var heightCm = ReadMeasure(request.HeightCm, "heightCm", CheckHeight, errors);
        var weightKg = ReadMeasure(request.WeightKg, "weightKg", CheckWeight, errors);

        var trainingExperienceLevel = ReadOptionalString(
            request.TrainingExperienceLevel,
            "trainingExperienceLevel",
            errors);
        if (trainingExperienceLevel is { Length: > ProfileRules.MaxTrainingExperienceLength })
        {
            errors["trainingExperienceLevel"] =
                [$"TrainingExperienceLevel cannot exceed {ProfileRules.MaxTrainingExperienceLength} characters."];
        }

        var availableDaysPerWeek = ReadAvailableDays(request.AvailableDaysPerWeek, errors);

        if (errors.Count > 0)
            return false;

        details = new OnboardingDetails(
            gender!.Value,
            dateOfBirth!.Value,
            fitnessGoal!.Value,
            physicalActivityLevel!.Value,
            heightCm!.Value,
            weightKg!.Value,
            trainingExperienceLevel,
            availableDaysPerWeek);
        return true;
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

    private static TEnum? ReadEnum<TEnum>(
        JsonElement? element,
        string field,
        bool required,
        IDictionary<string, string[]> errors)
        where TEnum : struct, Enum
    {
        if (!TryReadString(element, field, required, errors, out var raw))
            return null;

        if (ParseEnum<TEnum>(raw, out var value, out var error))
            return value;

        errors[field] = [error!];
        return null;
    }

    private static DateOnly? ReadDateOfBirth(
        JsonElement? element,
        DateOnly todayUtc,
        IDictionary<string, string[]> errors)
    {
        if (!TryReadString(element, "dateOfBirth", required: true, errors, out var raw))
            return null;

        if (TryParseDateOfBirth(raw, todayUtc, out var dateOfBirth, out var error))
            return dateOfBirth;

        errors["dateOfBirth"] = [error!];
        return null;
    }

    private static decimal? ReadMeasure(
        JsonElement? element,
        string field,
        Func<decimal?, ValidationResult> check,
        IDictionary<string, string[]> errors)
    {
        decimal? value = null;

        if (element is { } json && json.ValueKind != JsonValueKind.Null)
        {
            if (json.ValueKind != JsonValueKind.Number || !json.TryGetDecimal(out var parsed))
            {
                errors[field] = [$"{field} must be a number."];
                return null;
            }

            value = parsed;
        }

        var result = check(value);
        if (!result.IsValid && !errors.ContainsKey(field))
            errors[field] = [result.Detail!];

        return result.IsValid ? value : null;
    }

    private static string? ReadOptionalString(
        JsonElement? element,
        string field,
        IDictionary<string, string[]> errors)
        => TryReadString(element, field, required: false, errors, out var value) ? value : null;

    private static byte? ReadAvailableDays(
        JsonElement? element,
        IDictionary<string, string[]> errors)
    {
        if (element is not { } json || json.ValueKind == JsonValueKind.Null)
            return null;

        if (json.ValueKind != JsonValueKind.Number || !json.TryGetByte(out var days))
        {
            errors["availableDaysPerWeek"] = ["AvailableDaysPerWeek must be an integer."];
            return null;
        }

        if (days is < ProfileRules.MinAvailableDaysPerWeek or > ProfileRules.MaxAvailableDaysPerWeek)
        {
            errors["availableDaysPerWeek"] =
                [$"AvailableDaysPerWeek must be between {ProfileRules.MinAvailableDaysPerWeek} and {ProfileRules.MaxAvailableDaysPerWeek}."];
            return null;
        }

        return days;
    }

    private static bool TryReadString(
        JsonElement? element,
        string field,
        bool required,
        IDictionary<string, string[]> errors,
        out string? value)
    {
        value = null;

        if (element is not { } json || json.ValueKind == JsonValueKind.Null)
        {
            if (required)
                errors[field] = [$"{field} is required."];
            return false;
        }

        if (json.ValueKind != JsonValueKind.String)
        {
            errors[field] = [$"{field} must be a string value."];
            return false;
        }

        value = json.GetString();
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

    public static ValidationResult ValidateMeasurement(decimal heightCm, decimal weightKg)
        => CheckMeasure(heightCm, weightKg);

    private static bool HasTooManyDecimals(decimal value)
        => decimal.Round(value, ProfileRules.MaxDecimals) != value;
}
