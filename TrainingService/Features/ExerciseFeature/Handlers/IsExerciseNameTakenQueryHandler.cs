using MediatR;
using TrainingService.Domain.Entities;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.ExerciseFeature.Queries;
using TrainingService.Features.Shared;

namespace TrainingService.Features.ExerciseFeature.Handlers;

public sealed class IsExerciseNameTakenQueryHandler(IGenericRepository<Exercise> repository)
    : IRequestHandler<IsExerciseNameTakenQuery, RequestResponse<bool>>
{
    public async Task<RequestResponse<bool>> Handle(IsExerciseNameTakenQuery request, CancellationToken ct)
        => RequestResponse<bool>.Ok(await repository.ExistsAsync(
            e => !e.IsDeleted && e.Name == request.Name.Trim(), ct));
}
