using MediatR;
using TrainingService.Domain.Enums;
using TrainingService.Features.SessionExerciseFeature.WorkoutSession.Queries;
using TrainingService.Features.Shared;
using TrainingService.Features.WorkoutSessionFeature.CompleteWorkoutSession.Commands;

namespace TrainingService.Features.WorkoutSessionFeature.CompleteWorkoutSession.Orchestrators
{
    public class CompleteWorkoutSessionOrchestratorHandler
     : IRequestHandler<CompleteWorkoutSessionOrchestrator, RequestResponse<Guid>>
    {
        private readonly IMediator _mediator;

        public CompleteWorkoutSessionOrchestratorHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<RequestResponse<Guid>> Handle(
            CompleteWorkoutSessionOrchestrator request,
            CancellationToken ct)
        {
            var sessionResult = await _mediator.Send(
                new ExistingWorkoutSessionQuery(request.WorkoutSessionId), ct);

            if (!sessionResult.Success || sessionResult.Data == null)
                return RequestResponse<Guid>.Fail(
                    "Workout session not found.", 404);

            var session = sessionResult.Data;

            if (session.Status == SessionStatus.Completed)
                return RequestResponse<Guid>.Ok(
                    session.Id,
                    "Workout session is already completed.");

            if (session.Status != SessionStatus.InProgress)
                return RequestResponse<Guid>.Fail(
                    "Only an in-progress session can be completed.");

            var commandResult = await _mediator.Send(
                new CompleteWorkoutSessionCommand(request.WorkoutSessionId), ct);

            if (!commandResult.Success || commandResult.Data == Guid.Empty)
                return RequestResponse<Guid>.Fail(
                    commandResult.Message,
                    commandResult.StatusCode);

            return RequestResponse<Guid>.Ok(
                commandResult.Data,
                commandResult.Message);
        }
    }
}
