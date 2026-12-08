using TrainingService.Features.TrainingPrograms.ProgramRecommendations.Dtos;
using TrainingService.Infrastructure.Clients.FitnessProfile;

namespace TrainingService.Infrastructure.Clients
{
    public interface IFitnessProfileClient
    {
        Task<ProfileResult> GetProfileAsync(CancellationToken cancellationToken = default);
    }
}
