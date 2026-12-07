using FitnessApp.Auth;
using FitnessProfileService.Application.DTOs;
using FitnessProfileService.Domain.Enums;
using FitnessProfileService.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Application.Queries;

public sealed record GetTrainingPreferencesQuery : IRequest<TrainingPreferencesResponse?>;

public sealed class GetTrainingPreferencesQueryHandler(
    FitnessProfileDbContext db,
    ICurrentUser currentUser)
    : IRequestHandler<GetTrainingPreferencesQuery, TrainingPreferencesResponse?>
{
    public async Task<TrainingPreferencesResponse?> Handle(
        GetTrainingPreferencesQuery query,
        CancellationToken cancellationToken)
    {
        var profile = await db.FitnessProfiles
            .AsNoTracking()
            .Where(profile => profile.UserId == currentUser.UserId && !profile.IsDeleted)
            .FirstOrDefaultAsync(cancellationToken);

        if (profile?.TrainingExperienceLevel is not { } experience
            || profile.AvailableDaysPerWeek is not { } availableDays
            || !Enum.TryParse(experience, out TrainingExperienceLevel trainingExperienceLevel))
        {
            return null;
        }

        return new TrainingPreferencesResponse(
            profile.UserId,
            trainingExperienceLevel,
            profile.PhysicalActivityLevel,
            availableDays);
    }
}
