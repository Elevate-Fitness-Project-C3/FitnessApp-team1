using FitnessApp.Auth;
using FluentValidation;
using IdentityService.Api;
using IdentityService.Application;
using IdentityService.Application.Emails;
using IdentityService.Application.Sessions;
using IdentityService.Identity.CurrentUser;
using IdentityService.Identity.User_Login.Endpoints;
using IdentityService.Identity.User_Registration.Commands;
using IdentityService.Identity.User_Registration.EndPoint;
using IdentityService.Identity.User_Registration.Validation;
using IdentityService.Infrastructure.Emails;
using IdentityService.Infrastructure.Persistence.Contexts;
using IdentityService.Infrastructure.Persistence.Seeding;
using IdentityService.Infrastructure.Sessions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Paste the token only, without the word Bearer"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});
builder.Services.AddEmailVerification(builder.Configuration);
builder.Services.AddFitnessAuth(builder.Configuration);
builder.Services.AddRateLimiter(config =>
{
    config.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    config.AddFixedWindowLimiter("fixed", options =>
    {
        options.Window = TimeSpan.FromMinutes(10);
        options.PermitLimit = 5;
    });
});

builder.Services.AddValidatorsFromAssemblyContaining<RegisterViewModelValidation>();
builder.Services.AddMediatR(typeof(RegisterUserCommand).Assembly);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddDbContext<ResetPasswordDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
        sql => sql.MigrationsHistoryTable("__EFMigrationsHistory_ResetPassword")));

builder.Services.AddScoped<RoleSeeder>();

builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.AllowedForNewUsers = true;
    options.SignIn.RequireConfirmedEmail = true;
})
.AddEntityFrameworkStores<AppDbContext>();

builder.Services.Configure<AuthenticationOptions>(options =>
{
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
});

builder.Services.Configure<PasswordResetOptions>(builder.Configuration.GetSection("PasswordReset"));
builder.Services.AddSingleton<EmailQueue>();
builder.Services.AddSingleton<IEmailQueue>(sp => sp.GetRequiredService<EmailQueue>());
builder.Services.AddSingleton<IEmailQueueReader>(sp => sp.GetRequiredService<EmailQueue>());
builder.Services.AddHostedService<EmailBackgroundService>();
builder.Services.AddScoped<IRefreshSessionRevoker, RefreshSessionRevoker>();
builder.Services.AddScoped<PasswordResetService>();
builder.Services.TryAddSingleton(TimeProvider.System);

var app = builder.Build();

var applyMigrationsOnStartup = app.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup");

await using (var scope = app.Services.CreateAsyncScope())
{
    var appDbContext = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    if (applyMigrationsOnStartup)
    {
        await appDbContext.Database.MigrateAsync();
    }

    var roleSeeder = scope.ServiceProvider
        .GetRequiredService<RoleSeeder>();

    await roleSeeder.SeedRolesAsync();

    if (applyMigrationsOnStartup)
    {
        var emailVerificationDbContext = scope.ServiceProvider
            .GetRequiredService<EmailVerificationDbContext>();

        await emailVerificationDbContext.Database.MigrateAsync();

        var resetPasswordDbContext = scope.ServiceProvider
            .GetRequiredService<ResetPasswordDbContext>();

        await resetPasswordDbContext.Database.MigrateAsync();
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapSwagger().AllowAnonymous();
    app.MapSwaggerUI().AllowAnonymous();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapEmailVerificationEndpoints();
app.MapPasswordResetEndpoints();
app.MapCurrentUserEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapDevFakeRegistration();
    app.MapDevTokenEndpoint();
}

await app.RegisterUser();
app.UserLogin();

app.Run();
