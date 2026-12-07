using MediatR;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.Common.UserTrainingPrograms.GetActiveTrainingProgram.Queries;
using TrainingService.Features.Shared;
using TrainingService.Features.TrainingPrograms.Common.GetProgramScoringDetails.Queries;
using TrainingService.Features.TrainingPrograms.Common.Rules;
using TrainingService.Features.TrainingPrograms.ProgramRecommendations.Dtos; // عشان UserProfileDto
using TrainingService.Features.TrainingPrograms.SelectTrainingProgram.Orchestrator;
using TrainingService.Infrastructure.Clients;

namespace TrainingService.Features.TrainingPrograms.SelectTrainingProgram.Handlers
{
    public class SelectTrainingProgramCommandHandler
        : IRequestHandler<SelectTrainingProgramOrchestrator, RequestResponse<Unit>>
    {
        private readonly IGenericRepository<UserTrainingProgram> _userProgramRepo;
        private readonly IFitnessProfileClient _profileClient;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMediator _mediator;

        public SelectTrainingProgramCommandHandler(
            IGenericRepository<UserTrainingProgram> userProgramRepo,
            IFitnessProfileClient profileClient,
            IUnitOfWork unitOfWork,
            IMediator mediator)
        {
            _userProgramRepo = userProgramRepo;
            _profileClient = profileClient;
            _unitOfWork = unitOfWork;
            _mediator = mediator;
        }

        public async Task<RequestResponse<Unit>> Handle(
            SelectTrainingProgramOrchestrator request, CancellationToken cancellationToken)
        {
            var scoringResult = await _mediator.Send(new GetProgramScoringDetailsQuery(request.ProgramId), cancellationToken);

            if (!scoringResult.Success)
                return RequestResponse<Unit>.Fail(scoringResult.Message, scoringResult.StatusCode);

            var programDto = scoringResult.Data!;

            if (programDto.Status != ProgramStatus.Published)
                return RequestResponse<Unit>.Fail( $"Program is not available (Status: {programDto.Status}).", 409);

            if (programDto.AccessTier == AccessTier.Premium)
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

            var activeResult = await _mediator.Send(new GetActiveTrainingProgramQuery(request.UserId), cancellationToken);

            if (activeResult.Success)
            {
                if (activeResult.Data!.TrainingProgramId == request.ProgramId)
                    return RequestResponse<Unit>.Ok(Unit.Value, "Program is already active.");

                return RequestResponse<Unit>.Fail("You already have an active program. Use switch to change it.", 409);
            }

            var (_, warnings) = ProgramRecommendationRules.Calculate( programDto.Goal, programDto.Level, programDto.DaysPerWeek, profile);

            if (warnings.Count > 0 && !request.AcceptWarnings)
                return RequestResponse<Unit>.Fail("Program has compatibility warnings. Please review and confirm.", 400,
                    new Dictionary<string, string[]> { ["Warnings"] = warnings.ToArray() });

            var newAttempt = new UserTrainingProgram
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId,
                TrainingProgramId = programDto.ProgramId,
                Status = AttemptStatus.Active,
                StartedAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            _userProgramRepo.Add(newAttempt);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return RequestResponse<Unit>.Ok(Unit.Value, "Program selected successfully.");
        }
    }
}