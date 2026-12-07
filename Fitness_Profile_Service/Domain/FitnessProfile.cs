using FitnessProfileService.Domain.Enums;

namespace FitnessProfileService.Domain;

public class FitnessProfile : BaseEntity
{
    private FitnessProfile() { }

    public Guid UserId { get; private set; }
    public Gender Gender { get; private set; }
    public DateOnly DateOfBirth { get; private set; }
    public FitnessGoal PrimaryFitnessGoal { get; private set; }
    public PhysicalActivityLevel PhysicalActivityLevel { get; private set; }
    public string? TrainingExperienceLevel { get; private set; }
    public byte? AvailableDaysPerWeek { get; private set; }
    public bool IsOnboardingCompleted { get; private set; }

    public static FitnessProfile Create(
        Guid userId,
        Gender gender,
        DateOnly dateOfBirth,
        FitnessGoal goal,
        PhysicalActivityLevel activityLevel,
        DateTime nowUtc,
        string? trainingExperienceLevel = null,
        byte? availableDaysPerWeek = null) => new()
        {
            Id = Guid.NewGuid(),
            CreatedAt = nowUtc,
            UserId = userId,
            Gender = gender,
            DateOfBirth = dateOfBirth,
            PrimaryFitnessGoal = goal,
            PhysicalActivityLevel = activityLevel,
            TrainingExperienceLevel = string.IsNullOrWhiteSpace(trainingExperienceLevel)
                ? null
                : trainingExperienceLevel.Trim(),
            AvailableDaysPerWeek = availableDaysPerWeek
        };

    public bool UpdatePersonal(
        Gender? gender,
        DateOnly? dateOfBirth,
        FitnessGoal? primaryFitnessGoal,
        PhysicalActivityLevel? physicalActivityLevel,
        DateTime nowUtc)
    {
        var changed = false;

        if (gender.HasValue && Gender != gender.Value)
        {
            Gender = gender.Value;
            changed = true;
        }

        if (dateOfBirth.HasValue && DateOfBirth != dateOfBirth.Value)
        {
            DateOfBirth = dateOfBirth.Value;
            changed = true;
        }

        if (primaryFitnessGoal.HasValue && PrimaryFitnessGoal != primaryFitnessGoal.Value)
        {
            PrimaryFitnessGoal = primaryFitnessGoal.Value;
            changed = true;
        }

        if (physicalActivityLevel.HasValue && PhysicalActivityLevel != physicalActivityLevel.Value)
        {
            PhysicalActivityLevel = physicalActivityLevel.Value;
            changed = true;
        }

        if (changed)
            UpdatedAt = nowUtc;

        return changed;
    }

    public void RefreshOnboardingStatus(bool hasInitialMeasurement, DateTime nowUtc)
    {
        IsOnboardingCompleted =
            hasInitialMeasurement
            && DateOfBirth != default
            && Enum.IsDefined(Gender)
            && Enum.IsDefined(PrimaryFitnessGoal)
            && Enum.IsDefined(PhysicalActivityLevel);
        UpdatedAt = nowUtc;
    }

    public void UpdatePreferences(
        TrainingExperienceLevel trainingExperienceLevel,
        PhysicalActivityLevel physicalActivityLevel,
        int availableDaysPerWeek,
        DateTime nowUtc)
    {
        TrainingExperienceLevel = trainingExperienceLevel.ToString();
        PhysicalActivityLevel = physicalActivityLevel;
        AvailableDaysPerWeek = checked((byte)availableDaysPerWeek);
        UpdatedAt = nowUtc;
    }
}
