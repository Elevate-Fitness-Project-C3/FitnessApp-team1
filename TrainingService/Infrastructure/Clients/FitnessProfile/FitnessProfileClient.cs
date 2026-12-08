using System.Net;
using System.Text.Json;
using TrainingService.Domain.Enums;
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

                var profile = await response.Content.ReadFromJsonAsync<FitnessProfileWireResponse>(cancellationToken);
                if (profile is null || profile.UserId == Guid.Empty ||
                    !profile.IsOnboardingCompleted.HasValue)
                {
                    _logger.LogWarning("Fitness Profile Service returned an incomplete response contract");
                    return ProfileResult.ServiceUnavailable();
                }

                if (!profile.IsOnboardingCompleted.Value)
                    return ProfileResult.Incomplete();

                FitnessGoal? goal = profile.PrimaryFitnessGoal switch
                {
                    "LoseWeight" => FitnessGoal.WeightLoss,
                    "MaintainWeight" => FitnessGoal.GeneralFitness,
                    "GainMuscle" => FitnessGoal.MuscleGain,
                    _ => null
                };

                if (!goal.HasValue)
                {
                    _logger.LogWarning("Fitness Profile Service returned an unsupported fitness goal");
                    return ProfileResult.ServiceUnavailable();
                }

                return ProfileResult.Success(new UserProfileResponse(
                    profile.UserId, goal.Value, profile.TrainingExperienceLevel,
                    profile.AvailableDaysPerWeek, profile.IsOnboardingCompleted.Value));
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

