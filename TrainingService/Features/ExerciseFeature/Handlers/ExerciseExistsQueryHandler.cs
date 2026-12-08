using MediatR;
using TrainingService.Domain.Entities;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.ExerciseFeature.Queries;
using TrainingService.Features.Shared;

namespace TrainingService.Features.ExerciseFeature.Handlers;

public sealed class ExerciseExistsQueryHandler(IGenericRepository<Exercise> repository)
    : IRequestHandler<ExerciseExistsQuery, RequestResponse<bool>>
{
    public async Task<RequestResponse<bool>> Handle(ExerciseExistsQuery request, CancellationToken ct)
        => await repository.ExistsAsync(e => e.Id == request.ExerciseId && !e.IsDeleted && e.IsActive, ct)
            ? RequestResponse<bool>.Ok(true)
            : RequestResponse<bool>.Fail("Exercise not found or inactive.", 404);
}
