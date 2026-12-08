using FitnessApp.Auth;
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
        private readonly ICurrentUser _currentUser;
        public GetActiveTrainingProgramForUserOrchestratorHandler(IMediator mediator, ICurrentUser currentUser)
        {
            _mediator = mediator;
            _currentUser = currentUser;
        }
        public async Task<RequestResponse<GetActiveTrainingProgramForUserDto>> Handle(
          GetActiveTrainingProgramForUserOrchestrator request,
          CancellationToken ct)
        {
            // 1. Get the user's active attempt
            //var userId = _currentUser.UserId;
            var userId = Guid.Parse("55555555-0000-0000-0000-000000000001"); 
            var activeAttempt = await _mediator.Send(
                new GetActiveTrainingProgramForUserQuery(userId), ct);

            if (activeAttempt.Data == null)
                return RequestResponse<GetActiveTrainingProgramForUserDto>
                    .Fail("User has no active training program.");

            // 2. Get all slots belonging to this program
            var programSlotsQuery = await _mediator.Send(
                new GetProgramSlotsQuery(activeAttempt.Data.TrainingProgramId), ct);

            if (programSlotsQuery.Data == null)
                return RequestResponse<GetActiveTrainingProgramForUserDto>
                    .Fail("Failed to retrieve program slots.");

            var slots = programSlotsQuery.Data;

            // 3. Get completed slots for this specific attempt
            var slotStatus = await _mediator.Send(
                new GetCompletedProgramSlotsQuery(activeAttempt.Data.Id), ct);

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