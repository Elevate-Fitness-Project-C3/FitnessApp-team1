using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using MediatR;
using NutritionService.Application.Common.Models;
using NutritionService.Application.DTOs;
using NutritionService.Application.Orchestrators.GetMealRecommendations;
using NutritionService.Application.Queries.GetDailyCalorieTarget;
using NutritionService.Domain.Entities;
using NutritionService.Domain.Enums;
using Xunit;

namespace NutritionService.Tests;

public class MealRecommendationsTests : IClassFixture<NutritionWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly NutritionWebApplicationFactory _factory;

    public MealRecommendationsTests(NutritionWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private HttpClient CreateAuthenticatedClient(Guid userId)
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", TestTokens.Create(userId));
        return client;
    }

    private static Meal CreateInactiveMeal(string name, MealType type, int calories, double proteinGrams)
    {
        var meal = Meal.Create(name, type, calories, proteinGrams, DateTime.UtcNow);
        meal.Deactivate(DateTime.UtcNow);
        return meal;
    }

    [Fact]
    public async Task GetRecommendations_WithoutAuthorization_Returns401Unauthorized()
    {
        _factory.ResetDatabase();
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/nutrition/meals/recommendations");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetRecommendations_ExcludesInactiveMeals_InPersonalizedAndFallbackModes()
    {
        var userId = Guid.NewGuid();
        _factory.ResetDatabase();

        var activeMeal = Meal.Create("Active Oats", MealType.Breakfast, 400, 18, DateTime.UtcNow);
        var inactiveMeal = CreateInactiveMeal("Inactive Donut", MealType.Breakfast, 400, 5);
        _factory.Seed(activeMeal, inactiveMeal);

        // Personalized mode
        _factory.Seed(NutritionPreference.Create(userId, NutritionGoal.Maintain, DateTime.UtcNow));
        _factory.FitnessProfileClientStub.Result = FitnessProfileResult.Success(2000);

        var client = CreateAuthenticatedClient(userId);
        var personalizedResponse = await client.GetAsync("/api/nutrition/meals/recommendations");
        Assert.Equal(HttpStatusCode.OK, personalizedResponse.StatusCode);

        var personalizedBody = await personalizedResponse.Content.ReadFromJsonAsync<MealRecommendationsResponse>(JsonOptions);
        Assert.NotNull(personalizedBody);
        Assert.True(personalizedBody.IsPersonalized);
        Assert.Single(personalizedBody.Items);
        Assert.Equal("Active Oats", personalizedBody.Items[0].Name);

        // Fallback mode (different user without preference)
        var fallbackUserId = Guid.NewGuid();
        var fallbackClient = CreateAuthenticatedClient(fallbackUserId);
        var fallbackResponse = await fallbackClient.GetAsync("/api/nutrition/meals/recommendations");
        Assert.Equal(HttpStatusCode.OK, fallbackResponse.StatusCode);

        var fallbackBody = await fallbackResponse.Content.ReadFromJsonAsync<MealRecommendationsResponse>(JsonOptions);
        Assert.NotNull(fallbackBody);
        Assert.False(fallbackBody.IsPersonalized);
        Assert.Single(fallbackBody.Items);
        Assert.Equal("Active Oats", fallbackBody.Items[0].Name);
    }

    [Fact]
    public async Task GetRecommendations_GradualLoss_RanksDeterministicallyAndIncludesGuidance()
    {
        var userId = Guid.NewGuid();
        _factory.ResetDatabase();
        // TDEE 2500 -> GradualLoss = 2000 kcal/day. Lunch share = 35% = 700 kcal.
        _factory.Seed(NutritionPreference.Create(userId, NutritionGoal.GradualLoss, DateTime.UtcNow));
        _factory.FitnessProfileClientStub.Result = FitnessProfileResult.Success(2500);

        // Tie on distance from 700: 650 (dist 50) vs 750 (dist 50) -> GradualLoss prefers lower calories first (650 before 750)
        var lunchLowerCal = Meal.Create("Turkey Wrap", MealType.Lunch, 650, 35, DateTime.UtcNow);
        var lunchHigherCal = Meal.Create("Beef Bowl", MealType.Lunch, 750, 45, DateTime.UtcNow);
        var lunchLight = Meal.Create("Garden Salad", MealType.Lunch, 300, 15, DateTime.UtcNow);
        var lunchHeavy = Meal.Create("Double Burger", MealType.Lunch, 1100, 50, DateTime.UtcNow);
        _factory.Seed(lunchHeavy, lunchHigherCal, lunchLight, lunchLowerCal);

        var client = CreateAuthenticatedClient(userId);
        var response = await client.GetAsync("/api/nutrition/meals/recommendations?type=Lunch");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<MealRecommendationsResponse>(JsonOptions);
        Assert.NotNull(body);
        Assert.True(body.IsPersonalized);
        Assert.Equal(NutritionGoal.GradualLoss, body.Goal);
        Assert.Equal(2000, body.DailyTargetCalories);
        Assert.Equal(MealRecommendationsResponse.DefaultUnits, body.Units);
        Assert.Equal(MealRecommendationsResponse.PersonalizedStatus, body.Status);
        Assert.Equal(MealRecommendationsResponse.DefaultPortionGuidance, body.PortionGuidance);
        Assert.Equal(DailyCalorieTargetResponse.GeneralEstimateDisclaimer, body.Disclaimer);
        Assert.Contains("no single meal is intended to meet your entire daily calorie target", body.PortionGuidance, StringComparison.OrdinalIgnoreCase);

        Assert.Equal(4, body.TotalCount);
        Assert.Equal(
            ["Turkey Wrap", "Beef Bowl", "Garden Salad", "Double Burger"],
            body.Items.Select(i => i.Name).ToArray());

        Assert.Equal("Good fit", body.Items[0].SuitabilityLabel);
        Assert.Equal(650, body.Items[0].Calories);
        Assert.Equal(35m, body.Items[0].ProteinGrams);
        Assert.Contains("35%", body.Items[0].Reason);
        Assert.Contains("per-lunch portion reference", body.Items[0].Reason, StringComparison.OrdinalIgnoreCase);

        Assert.Equal("Lighter option", body.Items[2].SuitabilityLabel);
        Assert.Contains("compared with", body.Items[2].Reason, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("aligned with", body.Items[2].Reason, StringComparison.OrdinalIgnoreCase);

        Assert.Equal("Higher calorie option", body.Items[3].SuitabilityLabel);
        Assert.Contains("compared with", body.Items[3].Reason, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("aligned with", body.Items[3].Reason, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task GetRecommendations_GradualGain_RanksHigherProteinAndHigherCaloriesOnTies()
    {
        var userId = Guid.NewGuid();
        _factory.ResetDatabase();
        // TDEE 2000 -> GradualGain = 2300 kcal/day (assuming +300). Dinner share = 30% = 690 kcal.
        _factory.Seed(NutritionPreference.Create(userId, NutritionGoal.GradualGain, DateTime.UtcNow));
        _factory.FitnessProfileClientStub.Result = FitnessProfileResult.Success(2000);

        // Two meals equidistant from 690: 640 (dist 50) and 740 (dist 50), same protein -> GradualGain prefers higher calories (740)
        // And a higher-protein meal at same distance wins first
        var dinnerHighProtein = Meal.Create("Steak & Rice", MealType.Dinner, 640, 55, DateTime.UtcNow);
        var dinnerHigherCal = Meal.Create("Salmon Pasta", MealType.Dinner, 740, 40, DateTime.UtcNow);
        var dinnerLowerCal = Meal.Create("Chicken Pasta", MealType.Dinner, 640, 40, DateTime.UtcNow);
        _factory.Seed(dinnerLowerCal, dinnerHigherCal, dinnerHighProtein);

        var client = CreateAuthenticatedClient(userId);
        var response = await client.GetAsync("/api/nutrition/meals/recommendations?type=Dinner");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<MealRecommendationsResponse>(JsonOptions);
        Assert.NotNull(body);
        Assert.True(body.IsPersonalized);
        Assert.Equal(NutritionGoal.GradualGain, body.Goal);
        Assert.Equal(
            ["Steak & Rice", "Salmon Pasta", "Chicken Pasta"],
            body.Items.Select(i => i.Name).ToArray());
    }

    [Fact]
    public async Task GetRecommendations_Maintain_RanksByDistanceThenProteinDescending()
    {
        var userId = Guid.NewGuid();
        _factory.ResetDatabase();
        // TDEE 2000 -> Maintain = 2000 kcal/day. Breakfast share = 25% = 500 kcal.
        _factory.Seed(NutritionPreference.Create(userId, NutritionGoal.Maintain, DateTime.UtcNow));
        _factory.FitnessProfileClientStub.Result = FitnessProfileResult.Success(2000);

        var lowProtein = Meal.Create("Toast & Jam", MealType.Breakfast, 500, 10, DateTime.UtcNow);
        var highProtein = Meal.Create("Egg White Omelette", MealType.Breakfast, 500, 38, DateTime.UtcNow);
        _factory.Seed(lowProtein, highProtein);

        var client = CreateAuthenticatedClient(userId);
        var response = await client.GetAsync("/api/nutrition/meals/recommendations?type=Breakfast");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<MealRecommendationsResponse>(JsonOptions);
        Assert.NotNull(body);
        Assert.True(body.IsPersonalized);
        Assert.Equal(NutritionGoal.Maintain, body.Goal);
        Assert.Equal(["Egg White Omelette", "Toast & Jam"], body.Items.Select(i => i.Name).ToArray());
    }

    [Theory]
    [InlineData("NotFound")]
    [InlineData("Incomplete")]
    [InlineData("Unavailable")]
    public async Task GetRecommendations_WhenTargetUnavailable_Returns200CatalogFallback(string failureKind)
    {
        var userId = Guid.NewGuid();
        _factory.ResetDatabase();
        _factory.Seed(NutritionPreference.Create(userId, NutritionGoal.Maintain, DateTime.UtcNow));

        _factory.FitnessProfileClientStub.Result = failureKind switch
        {
            "NotFound" => FitnessProfileResult.NotFound(),
            "Incomplete" => FitnessProfileResult.Incomplete(),
            _ => FitnessProfileResult.Unavailable()
        };

        var snack = Meal.Create("Greek Yogurt", MealType.Snack, 180, 17, DateTime.UtcNow);
        var breakfastHigh = Meal.Create("Pancakes", MealType.Breakfast, 550, 12, DateTime.UtcNow);
        var breakfastLow = Meal.Create("Oatmeal", MealType.Breakfast, 320, 14, DateTime.UtcNow);
        _factory.Seed(snack, breakfastHigh, breakfastLow);

        var client = CreateAuthenticatedClient(userId);
        var response = await client.GetAsync("/api/nutrition/meals/recommendations");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<MealRecommendationsResponse>(JsonOptions);
        Assert.NotNull(body);
        Assert.False(body.IsPersonalized);
        Assert.Null(body.DailyTargetCalories);
        Assert.Equal(MealRecommendationsResponse.CatalogFallbackStatus, body.Status);
        Assert.Equal(_factory.FitnessProfileClientStub.Result.Message, body.Message);
        Assert.Equal(MealRecommendationsResponse.DefaultPortionGuidance, body.PortionGuidance);
        Assert.Equal(DailyCalorieTargetResponse.GeneralEstimateDisclaimer, body.Disclaimer);

        // Fallback sort: Type ascending (Breakfast=1, Snack=4), Calories ascending
        Assert.Equal(["Oatmeal", "Pancakes", "Greek Yogurt"], body.Items.Select(i => i.Name).ToArray());
        Assert.All(body.Items, item => Assert.Equal("Catalog meal", item.SuitabilityLabel));
    }

    [Fact]
    public async Task GetRecommendations_SupportsTypeFilteringAndPagination()
    {
        var userId = Guid.NewGuid();
        _factory.ResetDatabase();
        _factory.Seed(NutritionPreference.Create(userId, NutritionGoal.Maintain, DateTime.UtcNow));
        _factory.FitnessProfileClientStub.Result = FitnessProfileResult.Success(2000);

        // Lunch target = 700 kcal
        _factory.Seed(
            Meal.Create("Lunch A", MealType.Lunch, 700, 40, DateTime.UtcNow),
            Meal.Create("Lunch B", MealType.Lunch, 650, 35, DateTime.UtcNow),
            Meal.Create("Lunch C", MealType.Lunch, 500, 30, DateTime.UtcNow),
            Meal.Create("Breakfast Only", MealType.Breakfast, 400, 20, DateTime.UtcNow));

        var client = CreateAuthenticatedClient(userId);
        var page1Response = await client.GetAsync("/api/nutrition/meals/recommendations?type=Lunch&page=1&pageSize=2");
        var page2Response = await client.GetAsync("/api/nutrition/meals/recommendations?type=Lunch&page=2&pageSize=2");

        Assert.Equal(HttpStatusCode.OK, page1Response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, page2Response.StatusCode);

        var page1 = await page1Response.Content.ReadFromJsonAsync<MealRecommendationsResponse>(JsonOptions);
        var page2 = await page2Response.Content.ReadFromJsonAsync<MealRecommendationsResponse>(JsonOptions);

        Assert.NotNull(page1);
        Assert.NotNull(page2);

        Assert.Equal(3, page1.TotalCount);
        Assert.Equal(1, page1.Page);
        Assert.Equal(2, page1.PageSize);
        Assert.Equal(["Lunch A", "Lunch B"], page1.Items.Select(i => i.Name).ToArray());

        Assert.Equal(3, page2.TotalCount);
        Assert.Equal(2, page2.Page);
        Assert.Equal(2, page2.PageSize);
        Assert.Equal(["Lunch C"], page2.Items.Select(i => i.Name).ToArray());
    }

    [Theory]
    [InlineData(100_000_000)]
    [InlineData(int.MaxValue)]
    public async Task GetRecommendations_WithVeryLargePage_ReturnsEmptyItemsWithoutOverflow(int largePage)
    {
        var personalizedUserId = Guid.NewGuid();
        var fallbackUserId = Guid.NewGuid();
        _factory.ResetDatabase();

        _factory.Seed(
            Meal.Create("Lunch A", MealType.Lunch, 700, 40, DateTime.UtcNow),
            Meal.Create("Lunch B", MealType.Lunch, 650, 35, DateTime.UtcNow));

        // Personalized mode
        _factory.Seed(NutritionPreference.Create(personalizedUserId, NutritionGoal.Maintain, DateTime.UtcNow));
        _factory.FitnessProfileClientStub.Result = FitnessProfileResult.Success(2000);

        var personalizedClient = CreateAuthenticatedClient(personalizedUserId);
        var personalizedResponse = await personalizedClient.GetAsync(
            $"/api/nutrition/meals/recommendations?page={largePage}&pageSize=50");

        Assert.Equal(HttpStatusCode.OK, personalizedResponse.StatusCode);
        var personalizedBody = await personalizedResponse.Content.ReadFromJsonAsync<MealRecommendationsResponse>(JsonOptions);
        Assert.NotNull(personalizedBody);
        Assert.True(personalizedBody.IsPersonalized);
        Assert.Equal(largePage, personalizedBody.Page);
        Assert.Equal(50, personalizedBody.PageSize);
        Assert.Equal(2, personalizedBody.TotalCount);
        Assert.Empty(personalizedBody.Items);

        // Fallback mode
        var fallbackClient = CreateAuthenticatedClient(fallbackUserId);
        var fallbackResponse = await fallbackClient.GetAsync(
            $"/api/nutrition/meals/recommendations?page={largePage}&pageSize=50");

        Assert.Equal(HttpStatusCode.OK, fallbackResponse.StatusCode);
        var fallbackBody = await fallbackResponse.Content.ReadFromJsonAsync<MealRecommendationsResponse>(JsonOptions);
        Assert.NotNull(fallbackBody);
        Assert.False(fallbackBody.IsPersonalized);
        Assert.Equal(largePage, fallbackBody.Page);
        Assert.Equal(50, fallbackBody.PageSize);
        Assert.Equal(2, fallbackBody.TotalCount);
        Assert.Empty(fallbackBody.Items);
    }

    [Fact]
    public async Task GetRecommendations_PropagatesCallerCancellation()
    {
        var sender = new CancellingSender();
        var handler = new GetMealRecommendationsOrchestratorHandler(sender);

        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => handler.Handle(new GetMealRecommendationsOrchestratorRequest(), cts.Token));
    }

    private sealed class CancellingSender : ISender
    {
        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult<TResponse>(default!);
        }

        public Task Send<TRequest>(TRequest request, CancellationToken cancellationToken = default) where TRequest : IRequest
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.CompletedTask;
        }

        public Task<object?> Send(object request, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult<object?>(null);
        }

        public IAsyncEnumerable<TResponse> CreateStream<TResponse>(IStreamRequest<TResponse> request, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public IAsyncEnumerable<object?> CreateStream(object request, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
    }
}
