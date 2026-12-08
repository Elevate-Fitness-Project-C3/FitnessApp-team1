using MediatR;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.Shared;
using TrainingService.Features.TrainingPrograms.Common.GetProgramScoringDetails.Queries;
using TrainingService.Features.TrainingPrograms.Common.Rules;
using TrainingService.Features.TrainingPrograms.PreviewProgramSelection.Dtos;
using TrainingService.Features.TrainingPrograms.PreviewProgramSelection.Queries;
using TrainingService.Features.TrainingPrograms.ProgramRecommendations.Dtos; // عشان UserProfileDto
using TrainingService.Infrastructure.Clients;

namespace TrainingService.Features.TrainingPrograms.PreviewProgramSelection.Handlers
{
    public class PreviewProgramSelectionHandler
        : IRequestHandler<PreviewProgramSelectionQuery, RequestResponse<ProgramSelectionPreviewDto>>
    {
        private readonly IGenericRepository<TrainingProgram> _programRepo;
        private readonly IFitnessProfileClient _profileClient;
        private readonly IMediator _mediator;

        public PreviewProgramSelectionHandler(
            IGenericRepository<TrainingProgram> programRepo,
            IFitnessProfileClient profileClient,
            IMediator mediator)
        {
            _programRepo = programRepo;
            _profileClient = profileClient;
            _mediator = mediator;
        }

        public async Task<RequestResponse<ProgramSelectionPreviewDto>> Handle(
            PreviewProgramSelectionQuery request, CancellationToken cancellationToken)
        {
            var scoringResult = await _mediator.Send(
                new GetProgramScoringDetailsQuery(request.ProgramId), cancellationToken);

            if (!scoringResult.Success)
                return RequestResponse<ProgramSelectionPreviewDto>.Fail(scoringResult.Message, scoringResult.StatusCode);

            var program = scoringResult.Data!;

            var profileResult = await _profileClient.GetProfileAsync(cancellationToken);

            if (profileResult.IsServiceUnavailable)
                return RequestResponse<ProgramSelectionPreviewDto>.Fail("Fitness Profile Service is currently unavailable. Please try again later.", 503);

            if (!profileResult.IsSuccess || profileResult.Data == null || !profileResult.Data.IsOnboardingCompleted)
                return RequestResponse<ProgramSelectionPreviewDto>.Fail("Please complete your fitness profile first.", 400);

            var profile = new UserProfileDto(
                profileResult.Data.UserId,
                profileResult.Data.PrimaryFitnessGoal,
                profileResult.Data.TrainingExperienceLevel,
                profileResult.Data.AvailableDaysPerWeek,
                profileResult.Data.IsOnboardingCompleted
            );

            var (_, warnings) = ProgramRecommendationRules.Calculate(program.Goal, program.Level, program.DaysPerWeek, profile);

            var isPremium = program.AccessTier == AccessTier.Premium;
            var canSelect = program.Status == ProgramStatus.Published && !isPremium;

            return RequestResponse<ProgramSelectionPreviewDto>.Ok(
                new ProgramSelectionPreviewDto(
                    program.ProgramId,
                    program.Title,
                    IsCompatible: warnings.Count == 0,
                    Warnings: warnings,
                    IsPremium: isPremium,
                    CanSelect: canSelect));
        }
    }
}