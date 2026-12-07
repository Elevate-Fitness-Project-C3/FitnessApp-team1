using Elevate.Contracts;
using MassTransit;
using MediatR;
using ProgressService.Features.AchievementsFeature.Orchestrators;
using ProgressService.Features.completedworkoutRecordFeature.Commands;

namespace ProgressService.Features.completedworkoutRecordFeature.Consumers
{
    public class WorkoutCompletedConsumer : IConsumer<WorkoutCompletedMessage>
    {
        private readonly IMediator _mediator;

        public WorkoutCompletedConsumer(IMediator mediator) => _mediator = mediator;
        public async Task Consume(ConsumeContext<WorkoutCompletedMessage> context)
        {
            //1. Record the completed workout:

            var message = context.Message;
            await _mediator.Send(new RecordCompletedWorkoutCommand(
                message.UserId,
                message.WorkoutSessionId,
                message.TrainingProgramId,
                message.ProgramWorkoutSlotId,
                message.CompletedAtUtc),
                context.CancellationToken);

            //2. Evaluate achievements for the user:

            var result = await _mediator.Send(new EvaluateAchievementsOrchestrator(message.UserId), context.CancellationToken);

            if (!result.Success)
                throw new InvalidOperationException($"Achievement evaluation failed: {result.Message}");


        }
    }
}
