using MediatR;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.Common.UserTrainingPrograms.GetActiveTrainingProgram.Queries;
using TrainingService.Features.Common.WorkoutSessions.HasInProgressWorkoutSession.Queries;
using TrainingService.Features.Shared;
using TrainingService.Features.TrainingPrograms.Common.GetProgramScoringDetails.Queries;
using TrainingService.Features.TrainingPrograms.Common.Rules;
using TrainingService.Features.TrainingPrograms.ProgramRecommendations.Dtos;
using TrainingService.Features.TrainingPrograms.StopTrainingProgram.Commands;
using TrainingService.Features.TrainingPrograms.SwitchTrainingProgram.Commands;
using TrainingService.Features.TrainingPrograms.SwitchTrainingProgram.Orchestrator;
using TrainingService.Infrastructure.Clients;

namespace TrainingService.Features.TrainingPrograms.SwitchTrainingProgram.Handlers
{
    public class SwitchTrainingProgramOrchestratorHandler
        : IRequestHandler<SwitchTrainingProgramOrchestrator, RequestResponse<Unit>>
    {
        private readonly IMediator _mediator;
        private readonly IGenericRepository<UserTrainingProgram> _userProgramRepo;
        private readonly IFitnessProfileClient _profileClient;
        private readonly IUnitOfWork _unitOfWork;

        public SwitchTrainingProgramOrchestratorHandler(
            IMediator mediator,
            IGenericRepository<UserTrainingProgram> userProgramRepo,
            IFitnessProfileClient profileClient,
            IUnitOfWork unitOfWork)
        {
            _mediator = mediator;
            _userProgramRepo = userProgramRepo;
            _profileClient = profileClient;
            _unitOfWork = unitOfWork;
        }

        public async Task<RequestResponse<Unit>> Handle(SwitchTrainingProgramOrchestrator request, CancellationToken cancellationToken)
        {
            var scoringResult = await _mediator.Send( new GetProgramScoringDetailsQuery(request.NewProgramId), cancellationToken);

            if (!scoringResult.Success)
                return RequestResponse<Unit>.Fail(scoringResult.Message, scoringResult.StatusCode);

            var newProgram = scoringResult.Data!;

            if (newProgram.Status != ProgramStatus.Published)
                return RequestResponse<Unit>.Fail(
                    $"Program is not available (Status: {newProgram.Status}).", 409);

            if (newProgram.AccessTier == AccessTier.Premium)
                return RequestResponse<Unit>.Fail("Premium requires subscription.", 403);

            var profileResult = await _profileClient.GetProfileAsync(cancellationToken);

            if (profileResult.IsServiceUnavailable)
                return RequestResponse<Unit>.Fail(
                    "Fitness Profile Service is currently unavailable. Please try again later.", 503);

            if (!profileResult.IsSuccess || profileResult.Data == null || !profileResult.Data.IsOnboardingCompleted)
                return RequestResponse<Unit>.Fail("Please complete your fitness profile first.", 400);

            var profile = new UserProfileDto(
                profileResult.Data.UserId,
                profileResult.Data.PrimaryFitnessGoal,
                profileResult.Data.TrainingExperienceLevel,
                profileResult.Data.AvailableDaysPerWeek,
                profileResult.Data.IsOnboardingCompleted
            );

            var activeProgram = await _mediator.Send(new GetActiveTrainingProgramQuery(request.UserId), cancellationToken);

            if (!activeProgram.Success)
                return RequestResponse<Unit>.Fail("No active program to switch from.", 404);

            if (activeProgram.Data!.TrainingProgramId == request.NewProgramId)
                return RequestResponse<Unit>.Ok(Unit.Value, "Program is already active.");

            var sessionResult = await _mediator.Send(
                new HasInProgressWorkoutSessionQuery(request.UserId), cancellationToken);

            if (sessionResult.Data)
                return RequestResponse<Unit>.Fail(
                    "You have an in-progress workout session. Please finish or cancel it first.", 409);

            var (_, warnings) = ProgramRecommendationRules.Calculate(newProgram.Goal, newProgram.Level, newProgram.DaysPerWeek, profile);

            if (warnings.Count > 0 && !request.AcceptWarnings)
                return RequestResponse<Unit>.Fail("Program has compatibility warnings. Please review and confirm.", 400,
                    new Dictionary<string, string[]> { ["Warnings"] = warnings.ToArray() });

            await _unitOfWork.ExecuteAsync(async ct =>
            {
                var stopResult = await _mediator.Send( new StopActiveTrainingProgramCommand(activeProgram.Data!.Id), ct);

                if (!stopResult.Success)
                    throw new InvalidOperationException(stopResult.Message);

                var newAttempt = new UserTrainingProgram
                {
                    Id = Guid.NewGuid(),
                    UserId = request.UserId,
                    TrainingProgramId = newProgram.ProgramId,
                    Status = AttemptStatus.Active,
                    StartedAt = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow
                };
                _userProgramRepo.Add(newAttempt);

            }, cancellationToken);

            return RequestResponse<Unit>.Ok(Unit.Value, "Program switched successfully.");
        }
    }
}