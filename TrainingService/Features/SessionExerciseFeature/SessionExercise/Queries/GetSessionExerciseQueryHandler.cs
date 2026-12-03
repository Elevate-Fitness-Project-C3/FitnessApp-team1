using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.SessionExerciseFeature.DTOs.RecordPerformedExercises;
using TrainingService.Features.Shared;

namespace TrainingService.Features.SessionExerciseFeature.SessionExercise.Queries;

public class GetSessionExerciseQueryHandler
    : IRequestHandler<GetSessionExerciseQuery,
        RequestResponse<ExistingSessionExerciseDto>>
{
    private readonly IGenericRepository<Domain.Entities.SessionExercise> _sessionExerciseRepo;

    public GetSessionExerciseQueryHandler(
        IGenericRepository<Domain.Entities.SessionExercise> sessionExerciseRepo)
    => _sessionExerciseRepo = sessionExerciseRepo;
    

    public async Task<RequestResponse<ExistingSessionExerciseDto>> Handle(
        GetSessionExerciseQuery request,
        CancellationToken ct)
    {
        var query = _sessionExerciseRepo.GetAll();

        if (request.SessionExerciseId.HasValue)
        {
            query = query.Where(se =>
                se.Id == request.SessionExerciseId.Value);
        }
        else
        {
            query = query.Where(se =>
                se.WorkoutSessionId == request.WorkoutSessionId &&
                se.WorkoutExerciseId == request.WorkoutExerciseId);
        }

        var result = await query
            .Select(se => new ExistingSessionExerciseDto
            {
                Id = se.Id,
                WorkoutSessionId = se.WorkoutSessionId,
                WorkoutExerciseId = se.WorkoutExerciseId
            })
            .FirstOrDefaultAsync(ct);

        if (result == null)
            return RequestResponse<ExistingSessionExerciseDto>.Fail(
                "Session exercise not found.");

        return RequestResponse<ExistingSessionExerciseDto>.Ok(result);
    }
}