using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.ExerciseFeature.Commands;
using TrainingService.Features.Shared;

namespace TrainingService.Features.ExerciseFeature.Handlers;

public sealed class UpdateExerciseDescriptionCommandHandler(IGenericRepository<Exercise> repository)
    : IRequestHandler<UpdateExerciseDescriptionCommand, RequestResponse<Unit>>
{
    public async Task<RequestResponse<Unit>> Handle(UpdateExerciseDescriptionCommand request, CancellationToken ct)
    {
        var description = request.Description?.Trim();
        if (request.ExerciseId == Guid.Empty || string.IsNullOrWhiteSpace(description) ||
            description.Length > ExerciseFieldLimits.Description)
            return RequestResponse<Unit>.Fail("A valid exercise ID and description are required.", 400);

        var exercise = await repository.GetAll().SingleOrDefaultAsync(e => e.Id == request.ExerciseId, ct);
        if (exercise is null)
            return RequestResponse<Unit>.Fail("Exercise not found.", 404);
        exercise.Description = description;
        exercise.UpdatedAt = DateTime.UtcNow;
        repository.SaveInclude(exercise, nameof(Exercise.Description), nameof(Exercise.UpdatedAt));
        await repository.SaveChangesAsync(ct);
        return RequestResponse<Unit>.Ok(Unit.Value, "Exercise description updated successfully.");
    }
}
