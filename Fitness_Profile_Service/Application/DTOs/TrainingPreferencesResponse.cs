using FitnessProfileService.Domain.Enums;

namespace FitnessProfileService.Application.DTOs;

public sealed record TrainingPreferencesResponse(
    Guid UserId,
    TrainingExperienceLevel TrainingExperienceLevel,
    PhysicalActivityLevel PhysicalActivityLevel,
    int AvailableDaysPerWeek);
