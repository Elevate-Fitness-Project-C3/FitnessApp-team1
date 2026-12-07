using TrainingService.DTOs;
using TrainingService.Features.Shared;
using TrainingService.ViewModels.Exercise;

namespace TrainingService.Mapping;

public static class ExerciseMappingExtensions
{
    public static ExerciseViewModel ToExerciseViewModel(this ExerciseDto dto) => new()
    {
        Id = dto.Id, Name = dto.Name, Description = dto.Description,
        TargetMuscle = dto.TargetMuscle, TrackingType = dto.TrackingType,
        IsActive = dto.IsActive
    };

    public static BrowseExercisesViewModel ToBrowseExercisesViewModel(this PaginatedResult<ExerciseDto> page) => new()
    {
        Exercises = page.Items.Select(dto => dto.ToExerciseViewModel()).ToList(),
        TotalCount = page.TotalCount, PageIndex = page.PageIndex, PageSize = page.PageSize
    };
}
