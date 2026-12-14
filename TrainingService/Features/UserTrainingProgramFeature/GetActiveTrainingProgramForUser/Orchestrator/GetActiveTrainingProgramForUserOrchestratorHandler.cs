using MediatR;
using TrainingService.Features.ProgramWorkoutSlotFeature.GetProgramSlots;
using TrainingService.Features.Shared;
using TrainingService.Features.TrainingProgramFeature.GetActiveTrainingProgramForUser;
using TrainingService.Features.TrainingProgramFeature.GetActiveTrainingProgramForUser.Dtos;
using TrainingService.Features.UserTrainingProgramFeature.GetActiveTrainingProgramForUser.Queries;
using TrainingService.Features.UserTrainingProgramFeature.GetCompletedProgramSlots.Queries;

namespace TrainingService.Features.UserTrainingProgramFeature.GetActiveTrainingProgramForUser.Orchestrator
{
    public class GetActiveTrainingProgramForUserOrchestratorHandler : IRequestHandler<GetActiveTrainingProgramForUserOrchestrator, RequestResponse<GetActiveTrainingProgramForUserDto>>
    {
        private readonly IMediator _mediator;
        public GetActiveTrainingProgramForUserOrchestratorHandler(IMediator mediator)
        => _mediator = mediator;
        
        public async Task<RequestResponse<GetActiveTrainingProgramForUserDto>> Handle(
          GetActiveTrainingProgramForUserOrchestrator request,
          CancellationToken ct)
        {
            var activeAttempt = await _mediator.Send(
                new GetActiveTrainingProgramForUserQuery(request.UserId), ct);
            if (!activeAttempt.Success)
                return RequestResponse<GetActiveTrainingProgramForUserDto>
                    .Fail(activeAttempt.Message, activeAttempt.StatusCode);

            if (activeAttempt.Data == null)
                return RequestResponse<GetActiveTrainingProgramForUserDto>
                    .Fail("User has no active training program.",404);


            // 2. Get all slots belonging to this program
            var programSlotsQuery = await _mediator.Send(
                new GetProgramSlotsQuery(activeAttempt.Data.TrainingProgramId), ct);
            if (!programSlotsQuery.Success)
                return RequestResponse<GetActiveTrainingProgramForUserDto>
                    .Fail(programSlotsQuery.Message, programSlotsQuery.StatusCode);

            if (programSlotsQuery.Data == null)
                return RequestResponse<GetActiveTrainingProgramForUserDto>
                    .Fail("Failed to retrieve program slots.",404);


            var slots = programSlotsQuery.Data;

            // 3. Get completed slots for this specific attempt
            var slotStatus = await _mediator.Send(
                new GetCompletedProgramSlotsQuery(activeAttempt.Data.Id), ct);
            
            if (!slotStatus.Success)
                return RequestResponse<GetActiveTrainingProgramForUserDto>
                    .Fail(slotStatus.Message, slotStatus.StatusCode);

            if (slotStatus.Data == null)
                return RequestResponse<GetActiveTrainingProgramForUserDto>
                    .Fail("Failed to retrieve completed slots.");

            var completedSlotIds = slotStatus.Data
                .Select(s => s.SlotId)
                .ToHashSet();

            // 4. Determine completion status for every slot
            foreach (var slot in slots)
            {
                slot.isCompleted = completedSlotIds.Contains(slot.slotId);
            }

            // 5. Calculate progress
            var totalSlots = slots.Count;
            var completedSlots = slots.Count(s => s.isCompleted);

            var completionPercentage = totalSlots == 0
                ? 0
                : (int)Math.Round((double)completedSlots / totalSlots * 100);

            // 6. Find the next suggested workout
            var nextWorkout = slots
                .Where(s => !s.isCompleted)
                .OrderBy(s => s.weekNum)
                .ThenBy(s => s.dayNum)
                .FirstOrDefault();

            // 7. Build final response
            var response = new GetActiveTrainingProgramForUserDto
            {
                Id = activeAttempt.Data.Id,
                TrainingProgramId = activeAttempt.Data.TrainingProgramId,
                ProgramTitle = activeAttempt.Data.ProgramTitle,
                StartAt = activeAttempt.Data.StartAt,

                Progress = new ProgramProgressDto
                {
                    TotalSlots = totalSlots,
                    CompletedSlots = completedSlots,
                    CompletionPercentage = completionPercentage
                },

                NextSuggestedWorkout = nextWorkout,

                Weeks = slots
                .GroupBy(s => s.weekNum)
                .OrderBy(g => g.Key)
                .Select(g => new ProgramWeekDto
                {
                    WeekNumber = g.Key,
                    Days = g.OrderBy(s => s.dayNum).ToList()
                })
                .ToList()
            };
            
            return RequestResponse<GetActiveTrainingProgramForUserDto>.Ok(response);
        }
    }
}