using System.Net;
using System.Net.Http.Headers;
using TrainingService.Features.TrainingPrograms.ProgramRecommendations.Dtos;

namespace TrainingService.Infrastructure.Clients
{
    public class FitnessProfileClient : IFitnessProfileClient
    {
        private readonly HttpClient _httpClient;
       

        public FitnessProfileClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<UserProfileDto?> GetProfileAsync(CancellationToken cancellationToken = default)
        {
            var response = await _httpClient.GetAsync("/api/profile/me", cancellationToken);

            if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Conflict)
                return null;

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<UserProfileDto>(cancellationToken);
        }
    }

}
