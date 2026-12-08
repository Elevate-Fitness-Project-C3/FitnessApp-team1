using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging.Abstractions;
using TrainingService.Domain.Enums;
using TrainingService.Infrastructure.Clients;
using Xunit;

namespace TrainingService.Tests;

public sealed class FitnessProfileClientTests
{
    [Theory]
    [InlineData("LoseWeight", FitnessGoal.WeightLoss)]
    [InlineData("MaintainWeight", FitnessGoal.GeneralFitness)]
    [InlineData("GainMuscle", FitnessGoal.MuscleGain)]
    public async Task ReadsProviderResponseAndMapsGoal(string providerGoal, FitnessGoal expectedGoal)
    {
        var userId = Guid.NewGuid();
        using var http = CreateClient(new
        {
            userId, primaryFitnessGoal = providerGoal,
            trainingExperienceLevel = "Intermediate",
            availableDaysPerWeek = 4, isOnboardingCompleted = true
        });
        var client = new FitnessProfileClient(http, NullLogger<FitnessProfileClient>.Instance);
        var result = await client.GetProfileAsync();

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal(userId, result.Data!.UserId);
        Assert.Equal(expectedGoal, result.Data.PrimaryFitnessGoal);
        Assert.Equal("Intermediate", result.Data.TrainingExperienceLevel);
        Assert.Equal(4, result.Data.AvailableDaysPerWeek);
        Assert.True(result.Data.IsOnboardingCompleted);
    }

    [Fact]
    public async Task UnknownGoalIsInvalidDependencyResponse()
    {
        using var http = CreateClient(new
        {
            userId = Guid.NewGuid(), primaryFitnessGoal = "Unknown",
            isOnboardingCompleted = true
        });
        var result = await new FitnessProfileClient(http, NullLogger<FitnessProfileClient>.Instance).GetProfileAsync();
        Assert.True(result.IsServiceUnavailable);
        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task MissingOnboardingFlagIsInvalidDependencyResponse()
    {
        using var http = CreateClient(new
        {
            userId = Guid.NewGuid(), primaryFitnessGoal = "LoseWeight"
        });
        var result = await new FitnessProfileClient(http, NullLogger<FitnessProfileClient>.Instance).GetProfileAsync();
        Assert.True(result.IsServiceUnavailable);
    }

    private static HttpClient CreateClient(object payload) => new(new StubHandler(payload))
    {
        BaseAddress = new Uri("http://fitness-profile.test")
    };

    private sealed class StubHandler(object payload) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(payload)
            });
    }
}
