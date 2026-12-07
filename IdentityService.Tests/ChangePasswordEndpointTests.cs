using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace IdentityService.Tests;

public class ChangePasswordEndpointTests : IClassFixture<IdentityApiFactory>
{
    private const string CurrentPassword = "Password123!";
    private const string NewPassword = "ChangedPassword123!";

    private readonly IdentityApiFactory _factory;

    public ChangePasswordEndpointTests(IdentityApiFactory factory) => _factory = factory;

    [Fact]
    public async Task ChangePassword_without_token_returns_401_and_no_redirect()
    {
        var response = await _factory.Client.PostAsJsonAsync(
            "/api/Account/ChangePassword",
            new { currentPassword = CurrentPassword, newPassword = NewPassword });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Null(response.Headers.Location);

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("missing_token", doc.RootElement.GetProperty("code").GetString());
    }

    [Fact]
    public async Task ChangePassword_with_token_for_missing_user_returns_user_not_found()
    {
        var token = await CreateDevTokenAsync(Guid.NewGuid());

        var response = await PostAsync(token, CurrentPassword, NewPassword);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("user_not_found", doc.RootElement.GetProperty("code").GetString());
    }

    [Fact]
    public async Task ChangePassword_with_wrong_current_password_returns_invalid_current_password()
    {
        var response = await PostAsync(_factory.AccessToken, "WrongPassword123!", NewPassword);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("invalid_current_password", doc.RootElement.GetProperty("code").GetString());
    }

    [Fact]
    public async Task ChangePassword_with_same_password_returns_validation_error()
    {
        var response = await PostAsync(_factory.AccessToken, CurrentPassword, CurrentPassword);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var errors = doc.RootElement.GetProperty("errors").GetProperty("newPassword");
        Assert.Contains(
            "must be different from the current password.",
            errors.EnumerateArray().Select(e => e.GetString()));
    }

    [Fact]
    public async Task ChangePassword_with_valid_current_password_changes_password()
    {
        var response = await PostAsync(_factory.AccessToken, CurrentPassword, NewPassword);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var login = await _factory.Client.PostAsJsonAsync(
            "/api/Account/login",
            new { email = _factory.User.Email, password = NewPassword });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);

        // Restore the seeded password so this shared fixture stays deterministic.
        var restore = await PostAsync(_factory.AccessToken, NewPassword, CurrentPassword);
        Assert.Equal(HttpStatusCode.OK, restore.StatusCode);
    }

    private async Task<HttpResponseMessage> PostAsync(string token, string currentPassword, string newPassword)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/Account/ChangePassword")
        {
            Content = JsonContent.Create(new { currentPassword, newPassword })
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return await _factory.Client.SendAsync(request);
    }

    private async Task<string> CreateDevTokenAsync(Guid userId)
    {
        var response = await _factory.Client.PostAsJsonAsync(
            "/api/dev/token",
            new { userId, role = "User" });
        response.EnsureSuccessStatusCode();

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return doc.RootElement.GetProperty("access_token").GetString()!;
    }
}
