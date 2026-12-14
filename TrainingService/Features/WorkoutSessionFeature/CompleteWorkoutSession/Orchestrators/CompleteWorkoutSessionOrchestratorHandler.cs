using MediatR;
using TrainingService.Domain.Enums;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.SessionExerciseFeature.WorkoutSession.Queries;
using TrainingService.Features.Shared;
using TrainingService.Features.UserTrainingProgramFeature.CompleteUserTrainingProgram.Commands;
using TrainingService.Features.UserTrainingProgramFeature.GetCompletedProgramSlots.Queries;
using TrainingService.Features.UserTrainingProgramFeature.GetProgramWorkoutSlotCount.Queries;
using TrainingService.Features.WorkoutSessionFeature.CompleteWorkoutSession.Commands;
using TrainingService.Features.WorkoutSessionFeature.WorkoutSlotForUser.Queries;

namespace TrainingService.Features.WorkoutSessionFeature.CompleteWorkoutSession.Orchestrators
{
    public class CompleteWorkoutSessionOrchestratorHandler
     : IRequestHandler<CompleteWorkoutSessionOrchestrator, RequestResponse<Guid>>
    {
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;

        public CompleteWorkoutSessionOrchestratorHandler(IMediator mediator, IUnitOfWork unitOfWork)
        {
            _mediator = mediator;
            _unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse<Guid>> Handle(
            CompleteWorkoutSessionOrchestrator request,
            CancellationToken ct)
        {
            var sessionResult = await _mediator.Send(
                new ExistingWorkoutSessionQuery(request.UserId, request.WorkoutSessionId),
                ct);
            if (!sessionResult.Success)
                return RequestResponse<Guid>.Fail(sessionResult.Message, sessionResult.StatusCode);

            if (sessionResult.Data == null)
                return RequestResponse<Guid>.Fail("Workout session not found.", 404);

            var session = sessionResult.Data;

            if (session.Status == SessionStatus.Completed)
            {
                return RequestResponse<Guid>.Ok(
                    session.Id,
                    "Workout session is already completed.");
            }

            if (session.Status != SessionStatus.InProgress)
            {
                return RequestResponse<Guid>.Fail(
                    "Only an in-progress session can be completed.", 409);
            }

            if (session.ProgramId != session.SlotProgramId)
            {
                return RequestResponse<Guid>.Fail(
                    "Workout slot does not belong to the session's program attempt.",
                    400);
            }

            try
            {
                var completedSessionId = await _unitOfWork.ExecuteAsync(
                    async transactionCt =>
                    {
                        var completeSessionResult = await _mediator.Send(
                            new CompleteWorkoutSessionCommand(session.Id),
                            transactionCt);

                        if (!completeSessionResult.Success ||
                            completeSessionResult.Data == Guid.Empty)
                        {
                            throw new CompletionWorkflowException(
                                completeSessionResult.Message,
                                completeSessionResult.StatusCode);
                        }

                        var completedSlotsResult = await _mediator.Send(
                            new GetCompletedProgramSlotsQuery(
                                session.UserTrainingProgramId),
                            transactionCt);

                        if (!completedSlotsResult.Success ||
                            completedSlotsResult.Data == null)
                        {
                            throw new CompletionWorkflowException(
                                completedSlotsResult.Message,
                                completedSlotsResult.StatusCode);
                        }

                        var slotCountResult = await _mediator.Send(
                            new GetProgramWorkoutSlotCountQuery(session.ProgramId),
                            transactionCt);

                        if (!slotCountResult.Success ||
                            slotCountResult.Data <= 0)
                        {
                            throw new CompletionWorkflowException(
                                "The training program has no scheduled workout slots.",
                                400);
                        }

                        if (completedSlotsResult.Data.Count >= slotCountResult.Data)
                        {
                            var completeAttemptResult = await _mediator.Send(
                                new CompleteUserTrainingProgramCommand(
                                    session.UserTrainingProgramId,
                                    session.UserId),
                                transactionCt);

                            if (!completeAttemptResult.Success ||
                                completeAttemptResult.Data == Guid.Empty)
                            {
                                throw new CompletionWorkflowException(
                                    completeAttemptResult.Message,
                                    completeAttemptResult.StatusCode);
                            }
                        }

                        return completeSessionResult.Data;
                    },
                    ct);

                return RequestResponse<Guid>.Ok(
                    completedSessionId,
                    "Workout session completed successfully.");
            }
            catch (CompletionWorkflowException ex)
            {
                return RequestResponse<Guid>.Fail(
                    ex.Message,
                    ex.StatusCode);
            }
        }

        private sealed class CompletionWorkflowException(
            string message,
            int statusCode) : Exception(message)
        {
            public int StatusCode { get; } = statusCode;
        }
    }
}
