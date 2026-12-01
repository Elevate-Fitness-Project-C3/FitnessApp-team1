using MediatR;
using TrainingService.Features.Shared;
using TrainingService.Features.WorkoutSessionFeature.CreateWorkoutSession.Commands;
using TrainingService.Features.WorkoutSessionFeature.CreateWorkoutSession.Queries;
using TrainingService.Features.WorkoutSessionFeature.ExsitActiveProgramForUser.Queries;
using TrainingService.Features.WorkoutSessionFeature.WorkoutSlotForUser.Queries;

namespace TrainingService.Features.WorkoutSessionFeature.CreateWorkoutSession.orchestrators
{
    public class StartWorkoutSessionOrchestratorHandler:IRequestHandler<StartWorkoutSessionOrchestrator, RequestResponse<Guid>>
    {
        private readonly IMediator _mediator;
        public StartWorkoutSessionOrchestratorHandler(IMediator mediator)
        => _mediator = mediator;
        
        public async Task<RequestResponse<Guid>> Handle(StartWorkoutSessionOrchestrator request, CancellationToken ct)
        {
            var userId = Guid.Parse("b3f1c9e2-5d6a-4f8b-9c1e-2f3d4e5f6a7b"); // Replace with actual student ID retrieval logic

            //1-Get the slot — confirm the requested ProgramWorkoutSlot exists.
            var existingSlot = await _mediator.Send(
                new ExistingWorkoutSlotQuery(request.programWorkoutSlotId), ct);
            if(existingSlot == null || existingSlot.Data == null)
                return RequestResponse<Guid>.Fail("The requested Program Workout Slot does not exist.");
            

            //2-Get user's active program attempt 
            var existingActiveProgram = await _mediator.Send(
                new ExistingUserActiveProgram(userId), ct); 
            if(existingActiveProgram == null|| existingActiveProgram.Data == null)
                return RequestResponse<Guid>.Fail("No active training program found for the user.");

            var activeProgram = existingActiveProgram.Data;
            var slot = existingSlot.Data;

            // 3. Validate slot belongs to the active program
            if (slot.ProgramId != activeProgram.TrainingProgramId)
                return RequestResponse<Guid>.Fail(
            "The requested workout slot does not belong to the user's active training program.");

            // 4. Check for an existing InProgress session
            var existingInprogressSession = await _mediator.Send(
                new CheckUserInProgressWorkoutSessionQuery(userId, activeProgram.UserTrainingProgramId), ct);

            if (existingInprogressSession?.Data != null)
            {
                var existingSession = existingInprogressSession.Data;

                // Same slot: return the existing session.
                if (existingSession.ProgramWorkoutSlotId == request.programWorkoutSlotId)
                {
                    return RequestResponse<Guid>.Ok(
                        existingSession.WorkoutSessionId,
                        "A workout session is already in progress for this slot.");
                }

                // Different slot: reject starting another session.
                return RequestResponse<Guid>.Fail(
                    "A workout session is already in progress for a different slot.");
            }
            // 5. Start a new workout session
            var startWorkoutResponse = await _mediator.Send(new StartWorkoutSessionCommand(userId, activeProgram.UserTrainingProgramId, request.programWorkoutSlotId), ct);
            if(startWorkoutResponse == null || startWorkoutResponse.Data == Guid.Empty)
                return RequestResponse<Guid>.Fail("Failed to start a new workout session.");

            return RequestResponse<Guid>.Ok(startWorkoutResponse.Data, startWorkoutResponse.Message);
        }
    }
}
