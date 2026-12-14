using MediatR;
using TrainingService.Domain.Enums;
using TrainingService.Features.SessionExerciseFeature.WorkoutSession.Queries;
using TrainingService.Features.Shared;
using TrainingService.Features.WorkoutSessionFeature.CancelWorkoutSession.Commands;

namespace TrainingService.Features.WorkoutSessionFeature.CancelWorkoutSession.Orchestrators
{
    public class CancelWorkoutSessionOrchestratorHandler
    : IRequestHandler<CancelWorkoutSessionOrchestrator, RequestResponse<Guid>>
    {
        private readonly IMediator _mediator;

        public CancelWorkoutSessionOrchestratorHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<RequestResponse<Guid>> Handle(
            CancelWorkoutSessionOrchestrator request,
            CancellationToken ct)
        {
            var sessionResult = await _mediator.Send(
                new ExistingWorkoutSessionQuery( request.UserId, request.WorkoutSessionId), ct);

            if (!sessionResult.Success || sessionResult.Data == null)
                return RequestResponse<Guid>.Fail(
                    "Workout session not found.", 404);

            var session = sessionResult.Data;

            if (session.Status == SessionStatus.Cancelled)
                return RequestResponse<Guid>.Ok(
                    session.Id,
                    "Workout session is already cancelled.");

            if (session.Status != SessionStatus.InProgress)
                return RequestResponse<Guid>.Fail(
                    "Only an in-progress session can be cancelled.", 409);

            var commandResult = await _mediator.Send(
                new CancelWorkoutSessionCommand(request.WorkoutSessionId), ct);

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
