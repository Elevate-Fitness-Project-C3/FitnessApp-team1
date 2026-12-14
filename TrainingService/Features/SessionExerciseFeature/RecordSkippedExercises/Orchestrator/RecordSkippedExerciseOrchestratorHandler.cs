using MediatR;
using TrainingService.Domain.Enums;
using TrainingService.Features.SessionExerciseFeature.DTOs.RecordSkippedExercises;
using TrainingService.Features.SessionExerciseFeature.RecordSkippedExercises.Command;
using TrainingService.Features.SessionExerciseFeature.WorkoutExercise.Queries;
using TrainingService.Features.SessionExerciseFeature.WorkoutSession.Queries;
using TrainingService.Features.Shared;
// REMOVED (unused): TrainingService.Domain.IRepositories, ...SessionExercise.Queries

namespace TrainingService.Features.SessionExerciseFeature.RecordSkippedExercises.Orchestrator
{
    public class RecordSkippedExerciseOrchestratorHandler
        : IRequestHandler<RecordSkippedExerciseOrchestrator, RequestResponse<RecordSkippedExerciseDto>>
    {
        private readonly IMediator _mediator;
        public RecordSkippedExerciseOrchestratorHandler(IMediator mediator)
        => _mediator = mediator;

        public async Task<RequestResponse<RecordSkippedExerciseDto>> Handle(
            RecordSkippedExerciseOrchestrator request,
            CancellationToken ct)
        {
            // 1. Get session
            var sessionResult = await _mediator.Send(
                new ExistingWorkoutSessionQuery(request.UserId, request.WorkoutSessionId), ct);

            if (!sessionResult.Success)
                return RequestResponse<RecordSkippedExerciseDto>.Fail(
                    sessionResult.Message, sessionResult.StatusCode);

            if (sessionResult.Data == null)
                return RequestResponse<RecordSkippedExerciseDto>.Fail(
                    "Workout session not found.", 404);


            var session = sessionResult.Data;

            if (session.UserId != request.UserId)
                return RequestResponse<RecordSkippedExerciseDto>.Fail(
                    "Workout session not found.", 404);

            // 2. Validate session status
            if (session.Status != SessionStatus.InProgress)
                return RequestResponse<RecordSkippedExerciseDto>.Fail(
                    "Only an in-progress session can be updated.", 409);

            // 3. Get workout exercise
            var exerciseResult = await _mediator.Send(
                new ExistingWorkoutExerciseQuery(request.WorkoutExerciseId), ct);

            if (!exerciseResult.Success)
                return RequestResponse<RecordSkippedExerciseDto>.Fail(
                    exerciseResult.Message, exerciseResult.StatusCode);

            if (exerciseResult.Data == null)
                return RequestResponse<RecordSkippedExerciseDto>.Fail(
                    "Workout exercise not found.", 404);

            // 4. Validate exercise belongs to this session's workout
            if (exerciseResult.Data.WorkoutTemplateId != session.WorkoutId)
                return RequestResponse<RecordSkippedExerciseDto>.Fail(
                    "Exercise does not belong to this workout.", 400);

            // 5. Save skipped exercise
            var commandResult = await _mediator.Send(
                new RecordSkippedExercisesCommand(
                    request.WorkoutSessionId,
                    request.WorkoutExerciseId), ct);

            if (!commandResult.Success)
                return RequestResponse<RecordSkippedExerciseDto>.Fail(
                    commandResult.Message, commandResult.StatusCode);

            if (commandResult.Data == null)
                return RequestResponse<RecordSkippedExerciseDto>.Fail(
                    "Failed to record skipped exercise.", 500);

            return RequestResponse<RecordSkippedExerciseDto>.Ok(
                commandResult.Data);
        }
    }
}