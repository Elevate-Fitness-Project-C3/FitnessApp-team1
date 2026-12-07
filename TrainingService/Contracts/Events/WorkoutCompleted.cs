namespace TrainingService.Contracts.Events
{
    public record WorkoutCompleted
    {
        public Guid EventId { get; init; }
        public Guid SessionId { get; init; }
        public Guid UserId { get; init; }
        public Guid UserProgramId { get; init; }
        public Guid ProgramId { get; init; }

        // Workout template ID. ProgramWorkoutSlotId identifies the scheduled slot.
        public Guid ProgramWorkoutId { get; init; }
        public Guid ProgramWorkoutSlotId { get; init; }

        public DateTime CompletedAt { get; init; }
        public int EventVersion { get; init; } = 1;
    }
}
