using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.SessionExerciseFeature.DTOs.RecordSkippedExercises;
using TrainingService.Features.SessionExerciseFeature.RecordSkippedExercises.Command;
using TrainingService.Features.Shared;

public class RecordSkippedExercisesCommandHandler
    : IRequestHandler<RecordSkippedExercisesCommand,
        RequestResponse<RecordSkippedExerciseDto>>
{
    private readonly IGenericRepository<WorkoutSession> _workoutSessionRepo;
    private readonly IGenericRepository<SessionExercise> _sessionExerciseRepo;

    public RecordSkippedExercisesCommandHandler(
        IGenericRepository<WorkoutSession> workoutSessionRepo,
        IGenericRepository<SessionExercise> sessionExerciseRepo)
    {
        _workoutSessionRepo = workoutSessionRepo;
        _sessionExerciseRepo = sessionExerciseRepo;
    }
    public async Task<RequestResponse<RecordSkippedExerciseDto>> Handle(
    RecordSkippedExercisesCommand request,
    CancellationToken ct)
    {
        var entity = await _sessionExerciseRepo.GetAll()
            .FirstOrDefaultAsync(
                se => se.WorkoutSessionId == request.WorkoutSessionId &&
                      se.WorkoutExerciseId == request.WorkoutExerciseId,
                ct);

        bool isNew = entity == null;

        if (entity == null)
        {
            entity = new SessionExercise
            {
                WorkoutSessionId = request.WorkoutSessionId,
                WorkoutExerciseId = request.WorkoutExerciseId
            };
        }

        entity.Status = PerformedStatus.Skipped;
        entity.CompletedSets = null;
        entity.CompletedReps = null;
        entity.DurationSeconds = null;
        entity.WeightKg = null;
        entity.UpdatedAt = DateTime.UtcNow;

        if (isNew)
        {
            _sessionExerciseRepo.Add(entity);
        }
        else
        {
            _sessionExerciseRepo.SaveInclude(
                entity,
                nameof(SessionExercise.Status),
                nameof(SessionExercise.CompletedSets),
                nameof(SessionExercise.CompletedReps),
                nameof(SessionExercise.DurationSeconds),
                nameof(SessionExercise.WeightKg),
                nameof(SessionExercise.UpdatedAt));
        }

        await _sessionExerciseRepo.SaveChangesAsync(ct);

        var dto = new RecordSkippedExerciseDto
        {
            SessionExerciseId = entity.Id,
            WorkoutSessionId = entity.WorkoutSessionId,
            WorkoutExerciseId = entity.WorkoutExerciseId,
            Status = entity.Status
        };

        return RequestResponse<RecordSkippedExerciseDto>.Ok(dto);
    }
}