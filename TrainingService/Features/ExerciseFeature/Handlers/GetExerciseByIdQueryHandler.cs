using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.IRepositories;
using TrainingService.DTOs;
using TrainingService.Features.ExerciseFeature.Queries;
using TrainingService.Features.Shared;

namespace TrainingService.Features.ExerciseFeature.Handlers;

public sealed class GetExerciseByIdQueryHandler(IGenericRepository<Exercise> repository)
    : IRequestHandler<GetExerciseByIdQuery, RequestResponse<ExerciseDto>>
{
    public async Task<RequestResponse<ExerciseDto>> Handle(GetExerciseByIdQuery request, CancellationToken ct)
    {
        var dto = await repository.GetAll().AsNoTracking()
            .Where(e => e.Id == request.Id)
            .Select(e => new ExerciseDto
            {
                Id = e.Id, Name = e.Name, Description = e.Description,
                TargetMuscle = e.TargetMuscle, TrackingType = e.TrackingType,
                IsActive = e.IsActive
            }).SingleOrDefaultAsync(ct);
        return dto is null
            ? RequestResponse<ExerciseDto>.Fail("Exercise not found.", 404)
            : RequestResponse<ExerciseDto>.Ok(dto);
    }
}
