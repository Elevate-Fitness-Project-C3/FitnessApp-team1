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

public class GetProgramRecommendationsHandler: IRequestHandler<GetProgramRecommendationsQuery, RequestResponse<List<ProgramRecommendationDto>>>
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
        GetProgramRecommendationsQuery request,
        CancellationToken cancellationToken)
    {
        UserProfileDto? profile;
        try
        {
            profile = await _profileClient.GetProfileAsync(cancellationToken);
        }
        catch (UnauthorizedAccessException)
        {
            return RequestResponse<List<ProgramRecommendationDto>>.Fail("Unauthorized.", 401);
        }
        catch (Exception)
        {
            return RequestResponse<List<ProgramRecommendationDto>>.Fail("Recommendations are temporarily unavailable. Please try again later.", 503);
        }

        if (profile is null || !profile.IsOnboardingCompleted)
        {
            return RequestResponse<List<ProgramRecommendationDto>>.Fail("Please complete your fitness profile to get personalized recommendations.", 400);
        }

        var publishedPrograms = await _programRepo.GetAll()
           .Where(p => p.Status == ProgramStatus.Published)
           .Select(p => new
           {
               p.Id,
               p.Title,
               p.Goal,
               p.RequiredLevel,
               p.DaysPerWeek,
               p.Status,
               p.AccessTier
           })
           .ToListAsync(cancellationToken);

        var recommendations = publishedPrograms
            .Select(p =>
            {
                var programEntity = new TrainingProgram
                {
                    Id = p.Id,
                    Title = p.Title,
                    Goal = p.Goal,
                    RequiredLevel = p.RequiredLevel,
                    DaysPerWeek = p.DaysPerWeek,
                    Status = p.Status,
                    AccessTier = p.AccessTier
                };


                var (score, warnings) = ProgramRecommendationRules.Calculate(programEntity, profile);

                return new ProgramRecommendationDto(p.Id, p.Title, score, warnings);
            })
            .OrderByDescending(r => r.MatchScore)
            .ThenBy(r => r.Warnings.Count)
            .ThenBy(r => r.Title)
            .ToList();

        return RequestResponse<List<ProgramRecommendationDto>>.Ok(recommendations);
    }
}