using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using FitnessApp.Auth;
using IdentityService.Domain;
using IdentityService.Infrastructure.Persistence.Contexts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace IdentityService.Tests;


public sealed class IdentityApiFactory : WebApplicationFactory<Program>
{
    public const string SigningKey = "integration-test-signing-key-1234567890abcdef";
    private const string Password = "Password123!";
    private const string Email = "me-user@example.com";

    private readonly SqliteConnection _connection;

    public HttpClient Client { get; }
    public AppUser User { get; private set; } = null!;
    public string AccessToken { get; private set; } = "";

    public IdentityApiFactory()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        using (var db = new AppDbContext(
                   new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options))
        {
            db.Database.EnsureCreated();
        }

        Client = CreateClient();
        SeedAndLoginAsync().GetAwaiter().GetResult();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Issuer"] = "test-issuer",
                ["Jwt:Audience"] = "test-audience",
                ["Jwt:SigningKey"] = SigningKey,
                ["Verification:HmacKey"] = new string('k', 48),
                ["Email:From"] = "tests@example.com",
                ["Email:Smtp:Host"] = "localhost",
                ["Email:Smtp:Port"] = "1025",
                ["Database:ApplyMigrationsOnStartup"] = "false"
            });
        });

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            services.RemoveAll<AppDbContext>();
            services.AddDbContext<AppDbContext>(options => options.UseSqlite(_connection));


            services.RemoveAll<DbContextOptions<EmailVerificationDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<EmailVerificationDbContext>>();
            services.RemoveAll<EmailVerificationDbContext>();
            services.AddDbContext<EmailVerificationDbContext>(options => options.UseSqlite(_connection));
        });
    }

    private async Task SeedAndLoginAsync()
    {
        using (var scope = Services.CreateScope())
        {
            var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

            var user = new AppUser
            {
                UserName = Email,
                Email = Email,
                EmailConfirmed = true,
                IsEnabled = true
            };

            var created = await users.CreateAsync(user, Password);
            Assert.True(created.Succeeded, string.Join("; ", created.Errors.Select(e => e.Description)));

            var role = await users.AddToRoleAsync(user, Roles.User);
            Assert.True(role.Succeeded, string.Join("; ", role.Errors.Select(e => e.Description)));

            User = user;
        }

        var response = await Client.PostAsJsonAsync("/api/Account/login", new { email = Email, password = Password });
        response.EnsureSuccessStatusCode();

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        AccessToken = doc.RootElement.GetProperty("accessToken").GetString()!;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
            _connection.Dispose();
    }
}

public class CurrentUserEndpointTests : IClassFixture<IdentityApiFactory>
{
    private readonly IdentityApiFactory _factory;

    public CurrentUserEndpointTests(IdentityApiFactory factory) => _factory = factory;

    [Fact]
    public async Task Me_without_token_returns_401_and_no_redirect()
    {
        var response = await _factory.Client.GetAsync("/api/Account/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Null(response.Headers.Location);
    }

    [Fact]
    public async Task Me_with_valid_token_returns_only_expected_fields()
    {
        var response = await GetMeAsync(_factory.AccessToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = doc.RootElement;

        Assert.Equal(_factory.User.Id, root.GetProperty("id").GetString());
        Assert.Equal(_factory.User.Email, root.GetProperty("email").GetString());
        Assert.Equal(_factory.User.UserName, root.GetProperty("userName").GetString());
        Assert.True(root.GetProperty("emailConfirmed").GetBoolean());
        Assert.Contains(Roles.User, root.GetProperty("roles").EnumerateArray().Select(r => r.GetString()));

        var properties = root.EnumerateObject().Select(p => p.Name).ToArray();
        Assert.Equal(new[] { "id", "email", "userName", "emailConfirmed", "roles" }, properties);

        foreach (var forbidden in new[] { "passwordHash", "securityStamp", "concurrencyStamp", "isEnabled", "accessToken" })
            Assert.DoesNotContain(forbidden, properties);
    }

    [Fact]
    public async Task Me_with_token_for_missing_user_returns_401()
    {
        var token = await CreateDevTokenAsync(Guid.NewGuid());

        var response = await GetMeAsync(token);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public void Login_token_uses_short_claim_names_expected_by_shared_auth()
    {
        using var doc = ReadPayload(_factory.AccessToken);
        var payload = doc.RootElement;

        Assert.Equal(_factory.User.Id, payload.GetProperty("sub").GetString());
        Assert.Equal(_factory.User.Id, payload.GetProperty("nameid").GetString());
        Assert.Equal(_factory.User.Email, payload.GetProperty("email").GetString());
        Assert.Equal(Roles.User, payload.GetProperty("role").GetString());
        Assert.False(payload.TryGetProperty(
            "http://schemas.microsoft.com/ws/2008/06/identity/claims/role", out _));
    }

    [Fact]
    public async Task Login_token_sub_claim_matches_current_user_id()
    {
        var sub = ReadSubClaim(_factory.AccessToken);
        Assert.Equal(_factory.User.Id, sub);

        var response = await GetMeAsync(_factory.AccessToken);
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

        Assert.Equal(sub, doc.RootElement.GetProperty("id").GetString());
    }

    private async Task<HttpResponseMessage> GetMeAsync(string token)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/Account/me");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return await _factory.Client.SendAsync(request);
    }

    private async Task<string> CreateDevTokenAsync(Guid userId)
    {
        var response = await _factory.Client.PostAsJsonAsync("/api/dev/token", new { userId, role = Roles.User });
        response.EnsureSuccessStatusCode();

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return doc.RootElement.GetProperty("access_token").GetString()!;
    }

    private static string? ReadSubClaim(string token)
    {
        using var doc = ReadPayload(token);
        return doc.RootElement.GetProperty("sub").GetString();
    }

    private static JsonDocument ReadPayload(string token)
    {
        var payload = token.Split('.')[1].Replace('-', '+').Replace('_', '/');
        payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');

        return JsonDocument.Parse(Convert.FromBase64String(payload));
    }
}
