using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.Shared;
using TrainingService.Features.TrainingPrograms.Common.Rules;
using TrainingService.Features.TrainingPrograms.ProgramRecommendations.Dtos;
using TrainingService.Features.TrainingPrograms.ProgramRecommendations.Queries;
using TrainingService.Infrastructure.Clients;

namespace TrainingService.Features.TrainingPrograms.ProgramRecommendations.Handlers;

public class GetProgramRecommendationsHandler
    : IRequestHandler<GetProgramRecommendationsQuery, RequestResponse<List<ProgramRecommendationDto>>>
{
    private readonly IGenericRepository<TrainingProgram> _programRepo;
    private readonly IFitnessProfileClient _profileClient;

    public GetProgramRecommendationsHandler(
        IGenericRepository<TrainingProgram> programRepo,
        IFitnessProfileClient profileClient)
    {
        _programRepo = programRepo;
        _profileClient = profileClient;
    }

    public async Task<RequestResponse<List<ProgramRecommendationDto>>> Handle(
        GetProgramRecommendationsQuery request, CancellationToken cancellationToken)
    {
        var profileResult = await _profileClient.GetProfileAsync(cancellationToken);

        if (profileResult.IsServiceUnavailable)
            return RequestResponse<List<ProgramRecommendationDto>>.Fail(
                "Fitness Profile Service is currently unavailable. Please try again later.", 503);

        if (!profileResult.IsSuccess || profileResult.Data == null || !profileResult.Data.IsOnboardingCompleted)
            return RequestResponse<List<ProgramRecommendationDto>>.Fail(
                "Please complete your fitness profile to get personalized recommendations.", 400);

        // 2. Mapping من UserProfileResponse لـ UserProfileDto
        var profile = new UserProfileDto(
            profileResult.Data.UserId,
            profileResult.Data.PrimaryFitnessGoal,
            profileResult.Data.TrainingExperienceLevel,
            profileResult.Data.AvailableDaysPerWeek,
            profileResult.Data.IsOnboardingCompleted
        );

        var publishedPrograms = await _programRepo.GetAll()
            .Where(p => p.Status == ProgramStatus.Published)
            .Select(p => new
            {
                p.Id,
                p.Title,
                p.Goal,
                p.RequiredLevel,
                p.DaysPerWeek
            })
            .ToListAsync(cancellationToken);

        var recommendations = publishedPrograms
            .Select(p =>
            {
                var (score, warnings) = ProgramRecommendationRules.Calculate(
                    p.Goal, p.RequiredLevel, p.DaysPerWeek, profile);

                return new ProgramRecommendationDto(p.Id, p.Title, score, warnings);
            })
            .OrderByDescending(r => r.MatchScore)
            .ThenBy(r => r.Warnings.Count)
            .ThenBy(r => r.Title)
            .ToList();

        return RequestResponse<List<ProgramRecommendationDto>>.Ok(recommendations, "Recommendations retrieved successfully.");
    }
}