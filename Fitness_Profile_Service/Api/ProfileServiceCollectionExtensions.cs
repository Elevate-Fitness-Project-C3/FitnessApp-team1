using FitnessApp.Auth;
using FitnessProfileService.Application;
using FitnessProfileService.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Api;

public static class ProfileServiceCollectionExtensions
{
    public static IServiceCollection AddFitnessProfileServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is missing for FitnessProfileService.");

        services.AddDbContext<FitnessProfileDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
                sql.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorNumbersToAdd: null)));

        services.AddFitnessAuth(configuration);
        services.AddMediatR(typeof(ProfileServiceCollectionExtensions).Assembly);
        services.AddValidatorsFromAssembly(typeof(ProfileServiceCollectionExtensions).Assembly);

        services.AddSingleton(TimeProvider.System);
        services.AddScoped<ProfileService>();
        services.AddScoped<IOnboardingGate>(sp => sp.GetRequiredService<ProfileService>());

        return services;
    }
}
