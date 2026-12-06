using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.SessionExerciseFeature.DTOs.RecordPerformedExercises;
using TrainingService.Features.Shared;

namespace TrainingService.Features.SessionExerciseFeature.RecordPerformedExercise.Commands;

public class SaveSessionExerciseCommandHandler
    : IRequestHandler<SaveSessionExerciseCommand,
        RequestResponse<RecordPerformedExerciseDto>>
{
    private readonly IGenericRepository<Domain.Entities.SessionExercise> _sessionExerciseRepo;

    public SaveSessionExerciseCommandHandler(
        IGenericRepository<Domain.Entities.SessionExercise> sessionExerciseRepo)
    {
        _sessionExerciseRepo = sessionExerciseRepo;
    }
    public async Task<RequestResponse<RecordPerformedExerciseDto>> Handle(
    SaveSessionExerciseCommand request,
    CancellationToken ct)
    {
        Domain.Entities.SessionExercise? entity;
        bool isNew = false;

        if (request.SessionExerciseId.HasValue)
        {
            entity = await _sessionExerciseRepo.GetAll()
                .FirstOrDefaultAsync(
                    se => se.Id == request.SessionExerciseId.Value &&
                          se.WorkoutSessionId == request.WorkoutSessionId &&
                          se.WorkoutExerciseId == request.WorkoutExerciseId,
                    ct);

            if (entity is null)
            {
                return RequestResponse<RecordPerformedExerciseDto>.Fail(
                    "Session exercise not found.");
            }
        }
        else
        {
            entity = await _sessionExerciseRepo.GetAll()
                .FirstOrDefaultAsync(
                    se => se.WorkoutSessionId == request.WorkoutSessionId &&
                          se.WorkoutExerciseId == request.WorkoutExerciseId,
                    ct);

            if (entity is null)
            {
                entity = new Domain.Entities.SessionExercise
                {
                    WorkoutSessionId = request.WorkoutSessionId,
                    WorkoutExerciseId = request.WorkoutExerciseId
                };

                isNew = true;
            }
        }

        entity.Status = request.Status;
        entity.CompletedSets = request.CompletedSets;
        entity.CompletedReps = request.CompletedReps;
        entity.DurationSeconds = request.DurationSeconds;
        entity.WeightKg = request.WeightKg;
        entity.UpdatedAt = DateTime.UtcNow;

        if (isNew)
        {
            _sessionExerciseRepo.Add(entity);
        }
        else
        {
            _sessionExerciseRepo.SaveInclude(
                entity,
                nameof(entity.Status),
                nameof(entity.CompletedSets),
                nameof(entity.CompletedReps),
                nameof(entity.DurationSeconds),
                nameof(entity.WeightKg),
                nameof(entity.UpdatedAt));
        }

        await _sessionExerciseRepo.SaveChangesAsync(ct);

        var result = new RecordPerformedExerciseDto
        {
            Id = entity.Id,
            WorkoutSessionId = entity.WorkoutSessionId,
            WorkoutExerciseId = entity.WorkoutExerciseId,
            Status = entity.Status,
            CompletedSets = entity.CompletedSets,
            CompletedReps = entity.CompletedReps,
            DurationSeconds = entity.DurationSeconds,
            WeightKg = entity.WeightKg
        };

        return RequestResponse<RecordPerformedExerciseDto>.Ok(result);
    }
}