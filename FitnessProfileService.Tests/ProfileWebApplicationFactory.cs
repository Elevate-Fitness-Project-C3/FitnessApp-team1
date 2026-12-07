using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FitnessApp.Auth;
using FitnessProfileService.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;

namespace FitnessProfileService.Tests;

internal static class TestConfig
{
    public const string Issuer = "profile-test-issuer";
    public const string Audience = "profile-test-audience";
    public const string SigningKey = "profile-test-signing-key-that-is-definitely-long-enough-1234567890";

    public static Dictionary<string, string?> Values => new()
    {
        ["ConnectionStrings:DefaultConnection"] =
            "Server=localhost;Database=Unused;Trusted_Connection=True",
        ["Jwt:Issuer"] = Issuer,
        ["Jwt:Audience"] = Audience,
        ["Jwt:SigningKey"] = SigningKey
    };
}

internal static class TestTokens
{
    public static string Create(
        Guid userId,
        string? role = "User",
        DateTime? expires = null,
        string? signingKey = null)
    {
        var claims = new List<Claim> { new("sub", userId.ToString()) };
        if (role is not null)
            claims.Add(new Claim("role", role));

        var token = new JwtSecurityToken(
            issuer: TestConfig.Issuer,
            audience: TestConfig.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow.AddMinutes(-10),
            expires: expires ?? DateTime.UtcNow.AddHours(1),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey ?? TestConfig.SigningKey)),
                SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }


    public static string CreateLikeIdentityService(
        Guid userId,
        JwtOptions options,
        DateTime? expires = null)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(ClaimTypes.Email, "test@example.com"),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.Role, Roles.User)
        };

        var token = new JwtSecurityToken(
            issuer: options.Issuer,
            audience: options.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow.AddMinutes(-20),
            expires: expires ?? DateTime.UtcNow.AddHours(1),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SigningKey)),
                SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

internal sealed class TestClock(DateTimeOffset utcNow) : TimeProvider
{
    private DateTimeOffset _utcNow = utcNow;

    public override DateTimeOffset GetUtcNow() => _utcNow;

    public void SetUtcNow(DateTimeOffset utcNow) => _utcNow = utcNow;

    public void Advance(TimeSpan amount) => _utcNow += amount;
}

internal sealed class ProfileWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:;Foreign Keys=False");

    public TestClock Clock { get; } = new(new DateTimeOffset(2026, 12, 3, 10, 0, 0, TimeSpan.Zero));

    public ProfileWebApplicationFactory()
    {
        _connection.Open();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:DefaultConnection", TestConfig.Values["ConnectionStrings:DefaultConnection"]);
        builder.UseSetting("Jwt:Issuer", TestConfig.Issuer);
        builder.UseSetting("Jwt:Audience", TestConfig.Audience);
        builder.UseSetting("Jwt:SigningKey", TestConfig.SigningKey);

        builder.ConfigureAppConfiguration(
            (_, config) => config.AddInMemoryCollection(TestConfig.Values));

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<TimeProvider>();
            services.AddSingleton<TimeProvider>(Clock);

            services.RemoveAll<DbContextOptions<FitnessProfileDbContext>>();
            services.RemoveAll<DbContextOptions>();
            services.RemoveAll<IDbContextOptionsConfiguration<FitnessProfileDbContext>>();
            services.RemoveAll<FitnessProfileDbContext>();

            var sqlServerServices = services
                .Where(descriptor =>
                    descriptor.ServiceType.Assembly.GetName().Name == "Microsoft.EntityFrameworkCore.SqlServer" ||
                    descriptor.ImplementationType?.Assembly.GetName().Name == "Microsoft.EntityFrameworkCore.SqlServer")
                .ToList();

            foreach (var descriptor in sqlServerServices)
                services.Remove(descriptor);

            services.AddDbContext<FitnessProfileDbContext>(options => options.UseSqlite(_connection));
        });
    }

    public FitnessProfileDbContext CreateContext()
        => new(new DbContextOptionsBuilder<FitnessProfileDbContext>()
            .UseSqlite(_connection)
            .Options);

    public void ResetDatabase()
    {
        using var db = CreateContext();
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();
    }

    public void Seed(params object[] entities)
    {
        using var db = CreateContext();
        db.Database.EnsureCreated();
        db.AddRange(entities);
        db.SaveChanges();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _connection.Dispose();

        base.Dispose(disposing);
    }
}
