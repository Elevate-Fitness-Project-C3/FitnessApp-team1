using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.ExerciseFeature.Commands;
using TrainingService.Features.Shared;

namespace TrainingService.Features.ExerciseFeature.Handlers;

public sealed class DeactivateExerciseCommandHandler(IGenericRepository<Exercise> repository)
    : IRequestHandler<DeactivateExerciseCommand, RequestResponse<Unit>>
{
    public async Task<RequestResponse<Unit>> Handle(DeactivateExerciseCommand request, CancellationToken ct)
    {
        if (request.ExerciseId == Guid.Empty)
            return RequestResponse<Unit>.Fail("Exercise ID is required.", 400);
        var exercise = await repository.GetAll().SingleOrDefaultAsync(e => e.Id == request.ExerciseId, ct);
        if (exercise is null)
            return RequestResponse<Unit>.Fail("Exercise not found.", 404);
        if (!exercise.IsActive)
            return RequestResponse<Unit>.Ok(Unit.Value);
        exercise.IsActive = false;
        exercise.UpdatedAt = DateTime.UtcNow;
        repository.SaveInclude(exercise, nameof(Exercise.IsActive), nameof(Exercise.UpdatedAt));
        await repository.SaveChangesAsync(ct);
        return RequestResponse<Unit>.Ok(Unit.Value);
    }
}
