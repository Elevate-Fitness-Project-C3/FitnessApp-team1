using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using FitnessProfileService.Domain;
using FitnessProfileService.Domain.Enums;
using FitnessProfileService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace FitnessProfileService.Tests;

public sealed class ProfileApiTests : IDisposable
{
    private readonly ProfileWebApplicationFactory _factory = new();
    private readonly HttpClient _anonymous;

    public ProfileApiTests()
    {
        _anonymous = _factory.CreateClient();
        _factory.ResetDatabase();
    }

    [Fact]
    public async Task Status_WithTokenCreatedLikeIdentityService_Returns200()
    {
        var userId = Guid.NewGuid();
        var options = _factory.Services
            .GetRequiredService<Microsoft.Extensions.Options.IOptions<FitnessApp.Auth.JwtOptions>>()
            .Value;
        using var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer", TestTokens.CreateLikeIdentityService(userId, options));

        var response = await client.GetAsync("/api/profile/status");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(userId, doc.RootElement.GetProperty("userId").GetGuid());
        Assert.False(doc.RootElement.GetProperty("onboardingCompleted").GetBoolean());
    }

    [Fact]
    public async Task Status_WithTamperedSignature_Returns401()
    {
        var token = TestTokens.CreateLikeIdentityService(
            Guid.NewGuid(),
            new FitnessApp.Auth.JwtOptions
            {
                Issuer = TestConfig.Issuer,
                Audience = TestConfig.Audience,
                SigningKey = TestConfig.SigningKey
            });

        var parts = token.Split('.');
        var signature = parts[2].ToCharArray();
        signature[0] = signature[0] == 'A' ? 'B' : 'A';
        parts[2] = new string(signature);

        using var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer", string.Join('.', parts));

        var response = await client.GetAsync("/api/profile/status");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Status_WithExpiredToken_Returns401()
    {
        var token = TestTokens.CreateLikeIdentityService(
            Guid.NewGuid(),
            new FitnessApp.Auth.JwtOptions
            {
                Issuer = TestConfig.Issuer,
                Audience = TestConfig.Audience,
                SigningKey = TestConfig.SigningKey
            },
            expires: DateTime.UtcNow.AddMinutes(-10));

        using var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.GetAsync("/api/profile/status");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task PatchAndMeasurements_WithoutToken_Return401()
    {
        var patch = await _anonymous.PatchAsJsonAsync(
            "/api/profile",
            new { primaryFitnessGoal = "GainMuscle" });
        var post = await _anonymous.PostAsJsonAsync(
            "/api/profile/measurements",
            new { heightCm = 180m, weightKg = 80m });

        Assert.Equal(HttpStatusCode.Unauthorized, patch.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, post.StatusCode);
    }

    [Fact]
    public async Task PatchAndMeasurements_IncompleteOnboarding_Return403WithCode()
    {
        var userId = Guid.NewGuid();
        SeedProfile(userId, completed: false);
        var client = Client(userId);

        var patch = await client.PatchAsJsonAsync(
            "/api/profile",
            new { primaryFitnessGoal = "GainMuscle" });
        var post = await client.PostAsJsonAsync(
            "/api/profile/measurements",
            new { heightCm = 180m, weightKg = 80m });

        Assert.Equal(HttpStatusCode.Forbidden, patch.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, post.StatusCode);
        Assert.Contains("onboarding_incomplete", await patch.Content.ReadAsStringAsync());
        Assert.Contains("onboarding_incomplete", await post.Content.ReadAsStringAsync());
        Assert.Equal(0, MeasurementCount(userId));
    }

    [Fact]
    public async Task Patch_PartialUpdate_ChangesOnlySuppliedFieldsAndTouchesUpdatedAt()
    {
        var userId = Guid.NewGuid();
        var dob = new DateOnly(1990, 5, 4);
        SeedProfile(userId, gender: Gender.Male, dateOfBirth: dob,
            goal: FitnessGoal.LoseWeight, activity: PhysicalActivityLevel.Beginner);

        using (var db = _factory.CreateContext())
        {
            var seeded = await db.FitnessProfiles.AsNoTracking().SingleAsync(p => p.UserId == userId);
            Assert.Equal(seeded.UpdatedAt, seeded.CreatedAt);
        }

        _factory.Clock.Advance(TimeSpan.FromHours(2));
        var client = Client(userId);

        var response = await client.PatchAsJsonAsync("/api/profile", new
        {
            primaryFitnessGoal = "GainMuscle",
            physicalActivityLevel = "Expert"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = doc.RootElement;
        Assert.Equal(userId, root.GetProperty("userId").GetGuid());
        Assert.Equal("GainMuscle", root.GetProperty("primaryFitnessGoal").GetString());
        Assert.Equal("Expert", root.GetProperty("physicalActivityLevel").GetString());
        Assert.Equal("Male", root.GetProperty("gender").GetString());
        Assert.Equal("1990-05-04", root.GetProperty("dateOfBirth").GetString());

        using var after = _factory.CreateContext();
        var profile = await after.FitnessProfiles.AsNoTracking().SingleAsync(p => p.UserId == userId);
        Assert.Equal(Gender.Male, profile.Gender);
        Assert.Equal(dob, profile.DateOfBirth);
        Assert.Equal(FitnessGoal.GainMuscle, profile.PrimaryFitnessGoal);
        Assert.Equal(PhysicalActivityLevel.Expert, profile.PhysicalActivityLevel);
        Assert.Equal(_factory.Clock.GetUtcNow().UtcDateTime, profile.UpdatedAt!.Value);
    }

    [Fact]
    public async Task Patch_NoOp_DoesNotChangeUpdatedAt()
    {
        var userId = Guid.NewGuid();
        SeedProfile(userId, goal: FitnessGoal.MaintainWeight,
            activity: PhysicalActivityLevel.Intermediate);

        DateTime? originalUpdatedAt;
        using (var before = _factory.CreateContext())
        {
            originalUpdatedAt = (await before.FitnessProfiles.AsNoTracking()
                .SingleAsync(p => p.UserId == userId)).UpdatedAt;
        }

        _factory.Clock.Advance(TimeSpan.FromHours(3));

        var response = await Client(userId).PatchAsJsonAsync("/api/profile", new
        {
            gender = "Male",
            primaryFitnessGoal = "MaintainWeight",
            physicalActivityLevel = "Intermediate"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var after = _factory.CreateContext();
        var profile = await after.FitnessProfiles.AsNoTracking().SingleAsync(p => p.UserId == userId);
        Assert.Equal(originalUpdatedAt, profile.UpdatedAt);
    }

    [Fact]
    public async Task Patch_EmptyBody_Returns400AndWritesNothing()
    {
        var userId = Guid.NewGuid();
        SeedProfile(userId);
        var before = Snapshot(userId);

        var response = await Client(userId).PatchAsJsonAsync("/api/profile", new { });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(before, Snapshot(userId));

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(doc.RootElement.GetProperty("errors").TryGetProperty("request", out _));
    }

    [Theory]
    [InlineData("""{"gender":"Other"}""", "gender")]
    [InlineData("""{"gender":"1"}""", "gender")]
    [InlineData("""{"gender":1}""", "gender")]
    [InlineData("""{"dateOfBirth":20200101}""", "dateOfBirth")]
    [InlineData("""{"primaryFitnessGoal":"1"}""", "primaryFitnessGoal")]
    [InlineData("""{"primaryFitnessGoal":"Other"}""", "primaryFitnessGoal")]
    [InlineData("""{"physicalActivityLevel":"Superhuman"}""", "physicalActivityLevel")]
    [InlineData("""{"dateOfBirth":"2030-01-01"}""", "dateOfBirth")]
    [InlineData("""{"dateOfBirth":"2015-01-01"}""", "dateOfBirth")]
    [InlineData("""{"dateOfBirth":"1900-01-01"}""", "dateOfBirth")]
    [InlineData("""{"dateOfBirth":"03/12/2026"}""", "dateOfBirth")]
    public async Task Patch_InvalidInput_Returns400WithFieldErrorAndWritesNothing(
        string json,
        string expectedField)
    {
        var userId = Guid.NewGuid();
        SeedProfile(userId);
        var before = Snapshot(userId);

        var response = await Client(userId).PatchAsync(
            "/api/profile",
            new StringContent(json, Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(before, Snapshot(userId));

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(doc.RootElement.GetProperty("errors").TryGetProperty(expectedField, out _));
    }

    [Fact]
    public async Task Patch_IgnoresUserIdInBodyAndUsesTokenIdentity()
    {
        var userA = Guid.NewGuid();
        var userB = Guid.NewGuid();
        SeedProfile(userA, goal: FitnessGoal.LoseWeight);
        SeedProfile(userB, goal: FitnessGoal.LoseWeight);

        var response = await Client(userA).PatchAsJsonAsync("/api/profile", new
        {
            userId = userB,
            primaryFitnessGoal = "GainMuscle"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var db = _factory.CreateContext();
        var profileA = await db.FitnessProfiles.AsNoTracking().SingleAsync(p => p.UserId == userA);
        var profileB = await db.FitnessProfiles.AsNoTracking().SingleAsync(p => p.UserId == userB);

        Assert.Equal(FitnessGoal.GainMuscle, profileA.PrimaryFitnessGoal);
        Assert.Equal(FitnessGoal.LoseWeight, profileB.PrimaryFitnessGoal);
    }

    [Fact]
    public async Task Measurements_AreAppendOnlyAndIsolatedByUser()
    {
        var userA = Guid.NewGuid();
        var userB = Guid.NewGuid();
        SeedProfile(userA, addMeasurement: false);
        SeedProfile(userB, addMeasurement: false);

        var clientA = Client(userA);
        var clientB = Client(userB);

        var first = await clientA.PostAsJsonAsync(
            "/api/profile/measurements",
            new { heightCm = 180.5m, weightKg = 80.5m });
        var second = await clientA.PostAsJsonAsync(
            "/api/profile/measurements",
            new { heightCm = 181m, weightKg = 81m });
        var other = await clientB.PostAsJsonAsync(
            "/api/profile/measurements",
            new { heightCm = 160m, weightKg = 55m });

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(HttpStatusCode.Created, other.StatusCode);

        using var firstDoc = JsonDocument.Parse(await first.Content.ReadAsStringAsync());
        var firstJson = firstDoc.RootElement;
        Assert.True(firstJson.GetProperty("measurementId").GetInt64() > 0);
        Assert.Equal(180.5m, firstJson.GetProperty("heightCm").GetDecimal());
        Assert.Equal(80.5m, firstJson.GetProperty("weightKg").GetDecimal());

        Assert.Equal(2, MeasurementCount(userA));
        Assert.Equal(1, MeasurementCount(userB));

        var listA = await clientA.GetFromJsonAsync<JsonElement>("/api/profile/measurements");
        var listB = await clientB.GetFromJsonAsync<JsonElement>("/api/profile/measurements");

        Assert.Equal(2, listA.GetArrayLength());
        Assert.Equal(1, listB.GetArrayLength());

        var heightsA = listA.EnumerateArray()
            .Select(item => item.GetProperty("heightCm").GetDecimal())
            .OrderBy(height => height)
            .ToArray();
        Assert.Equal([180.5m, 181m], heightsA);
    }

    [Theory]
    [InlineData("""{"heightCm":99.9,"weightKg":70}""", "heightCm")]
    [InlineData("""{"heightCm":250.1,"weightKg":70}""", "heightCm")]
    [InlineData("""{"heightCm":180,"weightKg":29.9}""", "weightKg")]
    [InlineData("""{"heightCm":180,"weightKg":300.1}""", "weightKg")]
    [InlineData("""{"heightCm":180.55,"weightKg":70}""", "heightCm")]
    [InlineData("""{"heightCm":180,"weightKg":70.55}""", "weightKg")]
    [InlineData("""{"weightKg":70}""", "heightCm")]
    [InlineData("""{"heightCm":180}""", "weightKg")]
    public async Task Measurements_InvalidInput_Returns400WithFieldErrorAndWritesNothing(
        string json,
        string expectedField)
    {
        var userId = Guid.NewGuid();
        SeedProfile(userId);
        var before = MeasurementCount(userId);

        var response = await Client(userId).PostAsync(
            "/api/profile/measurements",
            new StringContent(json, Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(before, MeasurementCount(userId));

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(doc.RootElement.GetProperty("errors").TryGetProperty(expectedField, out _));
    }

    [Fact]
    public async Task GoalChange_HasNoOtherSideEffects()
    {
        var userId = Guid.NewGuid();
        SeedProfile(userId, goal: FitnessGoal.LoseWeight);
        var beforeMeasurements = MeasurementCount(userId);

        var response = await Client(userId).PatchAsJsonAsync("/api/profile", new
        {
            primaryFitnessGoal = "GainMuscle"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var db = _factory.CreateContext();
        var profile = await db.FitnessProfiles.AsNoTracking().SingleAsync(p => p.UserId == userId);
        Assert.Equal(FitnessGoal.GainMuscle, profile.PrimaryFitnessGoal);
        Assert.Equal(beforeMeasurements, await db.BodyMeasurements.CountAsync(m => m.UserId == userId));
        Assert.Equal(1, await db.FitnessProfiles.CountAsync(p => p.UserId == userId));
    }

    [Fact]
    public async Task ActivityChange_IsVisibleOnFreshGet()
    {
        var userId = Guid.NewGuid();
        SeedProfile(userId, activity: PhysicalActivityLevel.Beginner);
        var client = Client(userId);

        var patch = await client.PatchAsJsonAsync("/api/profile", new
        {
            physicalActivityLevel = "Expert"
        });
        var get = await client.GetAsync("/api/profile");

        Assert.Equal(HttpStatusCode.OK, patch.StatusCode);
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);

        using var doc = JsonDocument.Parse(await get.Content.ReadAsStringAsync());
        Assert.Equal("Expert", doc.RootElement.GetProperty("physicalActivityLevel").GetString());
    }

    [Fact]
    public async Task OnboardingWithEnumNames_StillWorks()
    {
        var userId = Guid.NewGuid();
        var response = await Client(userId).PostAsJsonAsync("/api/profile/onboarding", new
        {
            gender = "Male",
            dateOfBirth = "1995-05-04",
            fitnessGoal = "MaintainWeight",
            physicalActivityLevel = "Intermediate",
            heightCm = 180m,
            weightKg = 80m
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var get = await Client(userId).GetAsync("/api/profile");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);

        using var doc = JsonDocument.Parse(await get.Content.ReadAsStringAsync());
        Assert.True(doc.RootElement.GetProperty("isOnboardingCompleted").GetBoolean());
    }

    private HttpClient Client(Guid userId)
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", TestTokens.Create(userId));
        return client;
    }

    private void SeedProfile(
        Guid userId,
        bool completed = true,
        Gender gender = Gender.Male,
        DateOnly? dateOfBirth = null,
        FitnessGoal goal = FitnessGoal.LoseWeight,
        PhysicalActivityLevel activity = PhysicalActivityLevel.Beginner,
        bool addMeasurement = true)
    {
        var now = _factory.Clock.GetUtcNow().UtcDateTime;
        var profile = FitnessProfile.Create(
            userId,
            gender,
            dateOfBirth ?? new DateOnly(1990, 5, 4),
            goal,
            activity,
            now);

        if (completed)
            profile.RefreshOnboardingStatus(true, now);

        using var db = _factory.CreateContext();
        db.FitnessProfiles.Add(profile);

        if (completed && addMeasurement)
            db.BodyMeasurements.Add(BodyMeasurement.Create(userId, 180m, 80m, now));

        db.SaveChanges();
    }

    private int MeasurementCount(Guid userId)
    {
        using var db = _factory.CreateContext();
        return db.BodyMeasurements.Count(m => m.UserId == userId);
    }

    private ProfileSnapshot Snapshot(Guid userId)
    {
        using var db = _factory.CreateContext();
        var profile = db.FitnessProfiles.AsNoTracking().Single(p => p.UserId == userId);
        return new ProfileSnapshot(
            profile.Gender,
            profile.DateOfBirth,
            profile.PrimaryFitnessGoal,
            profile.PhysicalActivityLevel,
            profile.UpdatedAt);
    }

    private sealed record ProfileSnapshot(
        Gender Gender,
        DateOnly DateOfBirth,
        FitnessGoal PrimaryFitnessGoal,
        PhysicalActivityLevel PhysicalActivityLevel,
        DateTime? UpdatedAt);

    public void Dispose()
    {
        _factory.Dispose();
    }
}
