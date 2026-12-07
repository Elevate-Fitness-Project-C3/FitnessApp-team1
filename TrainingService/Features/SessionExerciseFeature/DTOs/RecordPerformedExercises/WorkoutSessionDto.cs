using TrainingService.Domain.Enums;

namespace TrainingService.Features.SessionExerciseFeature.DTOs.RecordPerformedExercises
{
    public class WorkoutSessionDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid UserTrainingProgramId { get; set; }
        public Guid ProgramWorkoutSlotId { get; set; }
        public Guid ProgramId { get; set; }
        public Guid SlotProgramId { get; set; }
        public Guid WorkoutId { get; set; }
        public SessionStatus Status { get; set; }
    }
    public class WorkoutExerciseDto
    {
        public Guid Id { get; set; }
        public Guid WorkoutTemplateId { get; set; }
        public TrackingType TrackingType { get; set; }
    }
}
