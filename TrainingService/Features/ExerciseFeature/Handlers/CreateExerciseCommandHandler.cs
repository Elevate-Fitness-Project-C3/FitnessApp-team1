using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.ExerciseFeature.Commands;
using TrainingService.Features.ExerciseFeature.Queries;
using TrainingService.Features.Shared;

namespace TrainingService.Features.ExerciseFeature.Handlers;

public sealed class CreateExerciseCommandHandler(IGenericRepository<Exercise> repository, IMediator mediator)
    : IRequestHandler<CreateExerciseCommand, RequestResponse<Guid>>
{
    public async Task<RequestResponse<Guid>> Handle(CreateExerciseCommand request, CancellationToken ct)
    {
        var name = request.Name?.Trim();
        var description = request.Description?.Trim();
        if (string.IsNullOrWhiteSpace(name) || name.Length > ExerciseFieldLimits.Name ||
            string.IsNullOrWhiteSpace(description) || description.Length > ExerciseFieldLimits.Description)
            return RequestResponse<Guid>.Fail("A valid name and description are required.", 400);
        if (!Enum.TryParse<MuscleGroup>(request.TargetMuscle, true, out var muscle) || !Enum.IsDefined(muscle))
            return RequestResponse<Guid>.Fail("Invalid target muscle.", 400);
        if (!Enum.TryParse<TrackingType>(request.TrackingType, true, out var tracking) || !Enum.IsDefined(tracking))
            return RequestResponse<Guid>.Fail("Invalid tracking type.", 400);

        var exists = await mediator.Send(new IsExerciseNameTakenQuery(name), ct);
        if (!exists.Success)
            return RequestResponse<Guid>.Fail(exists.Message, exists.StatusCode, exists.Errors);
        if (exists.Data)
            return RequestResponse<Guid>.Fail("Exercise name is already taken.", 409);

        var exercise = new Exercise
        {
            Name = name, Description = description, TargetMuscle = muscle,
            TrackingType = tracking, IsActive = true
        };
        repository.Add(exercise);
        try
        {
            await repository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sql &&
            (sql.Number is 2601 or 2627) && sql.Message.Contains("UX_Exercises_Name_NotDeleted", StringComparison.OrdinalIgnoreCase))
        {
            return RequestResponse<Guid>.Fail("Exercise name is already taken.", 409);
        }
        return RequestResponse<Guid>.Created(exercise.Id);
    }
}
