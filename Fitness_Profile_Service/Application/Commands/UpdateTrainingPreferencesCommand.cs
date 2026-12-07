using FitnessApp.Auth;
using FitnessProfileService.Application.DTOs;
using FitnessProfileService.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Application.Commands;

public sealed record UpdateTrainingPreferencesCommand(
    UpdateTrainingPreferencesRequest Request) : IRequest<TrainingPreferencesResponse?>;

public sealed class UpdateTrainingPreferencesCommandHandler(
    FitnessProfileDbContext db,
    ICurrentUser currentUser,
    TimeProvider clock)
    : IRequestHandler<UpdateTrainingPreferencesCommand, TrainingPreferencesResponse?>
{
    public async Task<TrainingPreferencesResponse?> Handle(
        UpdateTrainingPreferencesCommand command,
        CancellationToken cancellationToken)
    {
        var profile = await db.FitnessProfiles
            .FirstOrDefaultAsync(
                profile => profile.UserId == currentUser.UserId && !profile.IsDeleted,
                cancellationToken);

        if (profile is null)
            return null;

        profile.UpdatePreferences(
            command.Request.TrainingExperienceLevel,
            command.Request.PhysicalActivityLevel,
            command.Request.AvailableDaysPerWeek,
            clock.GetUtcNow().UtcDateTime);

        await db.SaveChangesAsync(cancellationToken);

        return new TrainingPreferencesResponse(
            profile.UserId,
            command.Request.TrainingExperienceLevel,
            command.Request.PhysicalActivityLevel,
            command.Request.AvailableDaysPerWeek);
    }
}
