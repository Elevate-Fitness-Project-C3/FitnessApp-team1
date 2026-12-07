using MediatR;
using TrainingService.DTOs;
using TrainingService.Features.Shared;

namespace TrainingService.Features.ExerciseFeature.Queries;

public record BrowseExercisesQuery(
    string? Name = null, string? TargetMuscle = null, string? TrackingType = null,
    int PageIndex = 1, int PageSize = 10, bool? IsActive = null)
    : IRequest<RequestResponse<PaginatedResult<ExerciseDto>>>;
