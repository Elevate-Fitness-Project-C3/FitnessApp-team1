using MediatR;
using TrainingService.Domain.Enums;
using TrainingService.Features.SessionExerciseFeature.DTOs.RecordPerformedExercises;
using TrainingService.Features.SessionExerciseFeature.RecordPerformedExercise.Commands;
using TrainingService.Features.SessionExerciseFeature.SessionExercise.Queries;
using TrainingService.Features.SessionExerciseFeature.WorkoutExercise.Queries;
using TrainingService.Features.SessionExerciseFeature.WorkoutSession.Queries;
using TrainingService.Features.Shared;

namespace TrainingService.Features.SessionExerciseFeature.RecordPerformedExercise.Orchestrators;

public class RecordSessionExerciseOrchestratorHandler
    : IRequestHandler<RecordSessionExerciseOrchestrator,
        RequestResponse<RecordPerformedExerciseDto>>
{
    private readonly IMediator _mediator;

    public RecordSessionExerciseOrchestratorHandler(IMediator mediator)
    => _mediator = mediator;

    public async Task<RequestResponse<RecordPerformedExerciseDto>> Handle(
        RecordSessionExerciseOrchestrator request, CancellationToken ct)
    {
        var sessionResult = await _mediator.Send(
            new ExistingWorkoutSessionQuery(request.UserId, request.WorkoutSessionId), ct);

        if (sessionResult.Data == null)
            return RequestResponse<RecordPerformedExerciseDto>.Fail("Workout session not found.", 404);

        var session = sessionResult.Data;

        if (session.Status != SessionStatus.InProgress)
            return RequestResponse<RecordPerformedExerciseDto>.Fail("Workout session is not in progress.", 409);

        var workoutExerciseResult = await _mediator.Send(
            new ExistingWorkoutExerciseQuery(request.WorkoutExerciseId), ct);

        if (workoutExerciseResult.Data is null)
            return RequestResponse<RecordPerformedExerciseDto>.Fail(
                "Workout exercise not found.", 404);

        var workoutExercise = workoutExerciseResult.Data;

        if (workoutExercise.WorkoutTemplateId != session.WorkoutId)
            return RequestResponse<RecordPerformedExerciseDto>.Fail(
                "Workout exercise does not belong to this session's workout.", 400);

        var existingResult = await _mediator.Send(
            new GetSessionExerciseQuery(
                request.SessionExerciseId,
                request.WorkoutSessionId,
                request.WorkoutExerciseId), ct);

        if (request.SessionExerciseId.HasValue &&
            existingResult.Data is null)
        {
            return RequestResponse<RecordPerformedExerciseDto>.Fail(
                "Session exercise not found.");
        }

        if (existingResult.Data != null &&
            (existingResult.Data.WorkoutSessionId != request.WorkoutSessionId ||
             existingResult.Data.WorkoutExerciseId != request.WorkoutExerciseId))
            return RequestResponse<RecordPerformedExerciseDto>.Fail(
                "Session exercise does not match the requested workout exercise.");
        

        if (request.WeightKg < 0)
            return RequestResponse<RecordPerformedExerciseDto>.Fail("Weight cannot be negative.");

        int? sets = null;
        int? reps = null;
        int? duration = null;
        decimal? weight = null;

        if (request.Status == PerformedStatus.Performed)
        {
            if (workoutExercise.TrackingType == TrackingType.Reps)
            {
                if (request.DurationSeconds.HasValue)
                    return RequestResponse<RecordPerformedExerciseDto>.Fail(
                        "Duration is not valid for a repetitions-based exercise.");

                if (request.CompletedSets is null or <= 0 ||
                    request.CompletedReps is null or <= 0)
                {
                    return RequestResponse<RecordPerformedExerciseDto>.Fail(
                        "Completed sets and reps must be greater than zero.");
                }

                sets = request.CompletedSets;
                reps = request.CompletedReps;
            }
            else if (workoutExercise.TrackingType == TrackingType.Duration)
            {
                if (request.CompletedSets.HasValue ||
                    request.CompletedReps.HasValue)
                {
                    return RequestResponse<RecordPerformedExerciseDto>.Fail(
                        "Sets and reps are not valid for a duration-based exercise.");
                }

                if (request.DurationSeconds is null or <= 0)
                    return RequestResponse<RecordPerformedExerciseDto>.Fail(
                        "Duration must be greater than zero.");

                duration = request.DurationSeconds;
            }

            weight = request.WeightKg;
        }
        var saveResult = await _mediator.Send(
            new SaveSessionExerciseCommand(
                request.SessionExerciseId,
                request.WorkoutSessionId,
                request.WorkoutExerciseId,
                request.Status,
                sets,
                reps,
                duration,
                weight), ct);
        if(!saveResult.Success || saveResult.Data == null)
            return RequestResponse<RecordPerformedExerciseDto>.Fail(saveResult.Message);
        return RequestResponse<RecordPerformedExerciseDto>.Ok(saveResult.Data);
    }
}