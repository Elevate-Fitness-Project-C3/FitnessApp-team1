using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using TrainingService.Features.TrainingPrograms.ProgramRecommendations.Dtos;
using TrainingService.Infrastructure.Clients.FitnessProfile;

namespace TrainingService.Infrastructure.Clients
{
    public class FitnessProfileClient : IFitnessProfileClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<FitnessProfileClient> _logger;

        public FitnessProfileClient(HttpClient httpClient, ILogger<FitnessProfileClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<ProfileResult> GetProfileAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                using var response = await _httpClient.GetAsync("/api/profile/me", cancellationToken);

                if (response.StatusCode == HttpStatusCode.NotFound)
                    return ProfileResult.NotFound();

                if (response.StatusCode == HttpStatusCode.Conflict)
                    return ProfileResult.Incomplete();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Fitness Profile Service returned {StatusCode}", (int)response.StatusCode);
                    return ProfileResult.ServiceUnavailable();
                }

                var profile = await response.Content.ReadFromJsonAsync<UserProfileResponse>(cancellationToken);

                return profile is null
                    ? ProfileResult.ServiceUnavailable()
                    : ProfileResult.Success(profile);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                _logger.LogWarning("Fitness Profile Service request timed out");
                return ProfileResult.ServiceUnavailable();     
            }
            catch (HttpRequestException ex)
            {
                _logger.LogWarning(ex, "Fitness Profile Service is unreachable");
                return ProfileResult.ServiceUnavailable();
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Fitness Profile Service returned an unexpected response");
                return ProfileResult.ServiceUnavailable();
            }
        }
    }
}

