using FitnessApp.Auth;
using FitnessProfileService.Application.DTOs;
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
        return await db.FitnessProfiles
            .AsNoTracking()
            .Where(profile => profile.UserId == currentUser.UserId && !profile.IsDeleted)
            .Select(profile => new TrainingPreferencesResponse(
                profile.UserId,
                profile.TrainingExperienceLevel,
                profile.PhysicalActivityLevel,
                profile.AvailableDaysPerWeek))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
