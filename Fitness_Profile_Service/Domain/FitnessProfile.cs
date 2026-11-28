using FitnessProfileService.Domain.Enums;

namespace FitnessProfileService.Domain;

public sealed class FitnessProfile : BaseEntity
{
    private FitnessProfile() { }

    public Guid UserId { get; private set; }
    public TrainingExperienceLevel TrainingExperienceLevel { get; private set; }
    public PhysicalActivityLevel PhysicalActivityLevel { get; private set; }
    public int AvailableDaysPerWeek { get; private set; }

    public static FitnessProfile Create(
        Guid userId,
        TrainingExperienceLevel trainingExperienceLevel,
        PhysicalActivityLevel physicalActivityLevel,
        int availableDaysPerWeek,
        DateTime nowUtc) => new()
        {
            Id = Guid.NewGuid(),
            CreatedAt = nowUtc,
            UserId = userId,
            TrainingExperienceLevel = trainingExperienceLevel,
            PhysicalActivityLevel = physicalActivityLevel,
            AvailableDaysPerWeek = availableDaysPerWeek
        };

    public void UpdatePreferences(
        TrainingExperienceLevel trainingExperienceLevel,
        PhysicalActivityLevel physicalActivityLevel,
        int availableDaysPerWeek,
        DateTime nowUtc)
    {
        TrainingExperienceLevel = trainingExperienceLevel;
        PhysicalActivityLevel = physicalActivityLevel;
        AvailableDaysPerWeek = availableDaysPerWeek;
        UpdatedAt = nowUtc;
    }
}
