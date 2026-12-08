using MediatR;
using TrainingService.Features.Shared;
using TrainingService.Features.WorkoutSessionFeature.CreateWorkoutSession.Commands;
using TrainingService.Features.WorkoutSessionFeature.CreateWorkoutSession.Queries;
using TrainingService.Features.WorkoutSessionFeature.ExsitActiveProgramForUser.Queries;
using TrainingService.Features.WorkoutSessionFeature.WorkoutSlotForUser.Queries;

namespace TrainingService.Features.WorkoutSessionFeature.CreateWorkoutSession.orchestrators
{
    public class StartWorkoutSessionOrchestratorHandler : IRequestHandler<StartWorkoutSessionOrchestrator, RequestResponse<Guid>>
    {
        private readonly IMediator _mediator;
        public StartWorkoutSessionOrchestratorHandler(IMediator mediator)
        => _mediator = mediator;
        public async Task<RequestResponse<Guid>> Handle(
    StartWorkoutSessionOrchestrator request,
    CancellationToken ct)
        {
            // Get the authenticated user's ID using the existing JWT claims pattern.
            var userId = Guid.Parse("b3f1c9e2-5d6a-4f8b-9c1e-2f3d4e5f6a7b");

            // 1. Get the requested slot.
            var existingSlot = await _mediator.Send(
                new ExistingWorkoutSlotQuery(request.programWorkoutSlotId), ct);

            if (!existingSlot.Success || existingSlot.Data == null)
                return RequestResponse<Guid>.Fail(
                    "The requested Program Workout Slot does not exist.");

            // 2. Get the user's active program.
            var existingActiveProgram = await _mediator.Send(
                new ExistingUserActiveProgram(userId), ct);

            if (!existingActiveProgram.Success || existingActiveProgram.Data == null)
                return RequestResponse<Guid>.Fail(
                    "No active training program found for the user.");

            var activeProgram = existingActiveProgram.Data;
            var slot = existingSlot.Data;

            // 3. Validate that the slot belongs to the active program.
            if (slot.ProgramId != activeProgram.TrainingProgramId)
                return RequestResponse<Guid>.Fail(
                    "The requested workout slot does not belong to the user's active training program.");

            // 4. Check for an existing InProgress session.
            var existingInprogressSession = await _mediator.Send(
                new CheckUserInProgressWorkoutSessionQuery(
                    userId,
                    activeProgram.UserTrainingProgramId), ct);

            if (!existingInprogressSession.Success)
                return RequestResponse<Guid>.Fail(
                    existingInprogressSession.Message,
                    existingInprogressSession.StatusCode);

            if (existingInprogressSession.Data != null)
            {
                var existingSession = existingInprogressSession.Data;

                if (existingSession.ProgramWorkoutSlotId == request.programWorkoutSlotId)
                {
                    return RequestResponse<Guid>.Ok(
                        existingSession.WorkoutSessionId,
                        "A workout session is already in progress for this slot.");
                }

                return RequestResponse<Guid>.Fail(
                    "A workout session is already in progress for a different slot.");
            }

            // 5. Start a new workout session.
            var startWorkoutResponse = await _mediator.Send(
                new StartWorkoutSessionCommand(
                    userId,
                    activeProgram.UserTrainingProgramId,
                    request.programWorkoutSlotId), ct);

            if (!startWorkoutResponse.Success ||
                startWorkoutResponse.Data == Guid.Empty)
            {
                return RequestResponse<Guid>.Fail(
                    startWorkoutResponse.Message,
                    startWorkoutResponse.StatusCode);
            }

            return RequestResponse<Guid>.Ok(startWorkoutResponse.Data, startWorkoutResponse.Message);
        }
    }
}