using FitnessProfileService.Domain.Enums;

namespace FitnessProfileService.Application.DTOs;

public sealed record UpdateTrainingPreferencesRequest(
    TrainingExperienceLevel TrainingExperienceLevel,
    PhysicalActivityLevel PhysicalActivityLevel,
    int AvailableDaysPerWeek);
