using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Domain.IRepositories;
using TrainingService.DTOs;
using TrainingService.Features.ExerciseFeature.Queries;
using TrainingService.Features.Shared;

namespace TrainingService.Features.ExerciseFeature.Handlers;

public sealed class BrowseExercisesQueryHandler(IGenericRepository<Exercise> repository)
    : IRequestHandler<BrowseExercisesQuery, RequestResponse<PaginatedResult<ExerciseDto>>>
{
    public async Task<RequestResponse<PaginatedResult<ExerciseDto>>> Handle(BrowseExercisesQuery request, CancellationToken ct)
    {
        if (request.PageIndex < 1 || request.PageSize is < 1 or > 100 ||
            ((long)request.PageIndex - 1) * request.PageSize > int.MaxValue)
            return RequestResponse<PaginatedResult<ExerciseDto>>.Fail("Invalid pagination parameters.", 400);

        var query = repository.GetAll().AsNoTracking()
            .Where(e=>e.IsActive==true);
        if (!string.IsNullOrWhiteSpace(request.Name))
            query = query.Where(e => e.Name.Contains(request.Name.Trim()));
        if (request.IsActive.HasValue)
            query = query.Where(e => e.IsActive == request.IsActive.Value);
        if (!string.IsNullOrWhiteSpace(request.TargetMuscle))
        {
            if (!Enum.TryParse<MuscleGroup>(request.TargetMuscle, true, out var muscle) || !Enum.IsDefined(muscle))
                return RequestResponse<PaginatedResult<ExerciseDto>>.Fail("Invalid target muscle.", 400);
            query = query.Where(e => e.TargetMuscle == muscle);
        }
        if (!string.IsNullOrWhiteSpace(request.TrackingType))
        {
            if (!Enum.TryParse<TrackingType>(request.TrackingType, true, out var tracking) || !Enum.IsDefined(tracking))
                return RequestResponse<PaginatedResult<ExerciseDto>>.Fail("Invalid tracking type.", 400);
            query = query.Where(e => e.TrackingType == tracking);
        }

        var count = await query.CountAsync(ct);
        var items = await query.OrderBy(e => e.Name).ThenBy(e => e.Id)
            .Skip(checked((request.PageIndex - 1) * request.PageSize)).Take(request.PageSize)
            .Select(e => new ExerciseDto
            {
                Id = e.Id, Name = e.Name, Description = e.Description,
                TargetMuscle = e.TargetMuscle, TrackingType = e.TrackingType,
            }).ToListAsync(ct);

        return RequestResponse<PaginatedResult<ExerciseDto>>.Ok(
            new PaginatedResult<ExerciseDto>(items, count, request.PageIndex, request.PageSize));
    }
}
