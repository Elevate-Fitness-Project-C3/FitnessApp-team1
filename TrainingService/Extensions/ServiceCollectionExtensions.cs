using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.ProgramWorkoutSlotFeature.CreateProgramWorkoutSlot.Endpoints;
using TrainingService.Features.SessionExerciseFeature.RecordPerformedExercise.Endpoints;
using TrainingService.Features.SessionExerciseFeature.RecordSkippedExercises.Endpoints;
using TrainingService.Features.Shared.Validation;
using TrainingService.Features.TrainingProgramFeature.Endpoints;
using TrainingService.Features.TrainingPrograms.ArchiveTrainingProgram.Endpoints;
using TrainingService.Features.TrainingPrograms.PreviewProgramSelection.Endpoints;
using TrainingService.Features.TrainingPrograms.ProgramRecommendations.Endpoints;
using TrainingService.Features.TrainingPrograms.PublishTrainingProgram.Endpoints;
using TrainingService.Features.TrainingPrograms.SelectTrainingProgram.Endpoints;
using TrainingService.Features.TrainingPrograms.StopTrainingProgram.Endpoints;
using TrainingService.Features.TrainingPrograms.SwitchTrainingProgram.Endpoints;
using TrainingService.Features.UserTrainingProgramFeature.GetActiveTrainingProgramForUser.Endpoints;
using TrainingService.Features.WorkoutSessionFeature.CancelWorkoutSession.Endpoints;
using TrainingService.Features.WorkoutSessionFeature.CompleteWorkoutSession.Endpoints;
using TrainingService.Features.WorkoutSessionFeature.CreateWorkoutSession.Endpoints;
using TrainingService.Infrastructure.Clients;
using TrainingService.Infrastructure.Clients.FitnessProfile;
using TrainingService.Infrastructure.DataAccess;
using TrainingService.Infrastructure.Persistence;
using MassTransit;

namespace TrainingService.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSqlServerConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is missing.");

        services.AddDbContext<TrainingDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
                sql.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorNumbersToAdd: null)));

        return services;
    }

    public static IServiceCollection AddMediatRConfiguration(
        this IServiceCollection services)
    {
        services.AddMediatR(
            typeof(ServiceCollectionExtensions).Assembly);

        services.AddValidatorsFromAssembly(
            typeof(ServiceCollectionExtensions).Assembly);

        services.AddTransient(
            typeof(IPipelineBehavior<,>),
            typeof(ValidationBehavior<,>));

        return services;
    }

    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped(
            typeof(IGenericRepository<>),
            typeof(GenericRepository<>));

        return services;
    }
    public static IServiceCollection AddMassTransitConfiguration(
    this IServiceCollection services,
    IConfiguration configuration)
    {
        var host = configuration["RabbitMQ:Host"]
            ?? throw new InvalidOperationException("RabbitMQ:Host is missing.");

        var virtualHost = configuration["RabbitMQ:VirtualHost"] ?? "/";

        var username = configuration["RabbitMQ:Username"]
            ?? throw new InvalidOperationException("RabbitMQ:Username is missing.");

        var password = configuration["RabbitMQ:Password"]
            ?? throw new InvalidOperationException("RabbitMQ:Password is missing.");

        services.AddMassTransit(x =>
        {
            x.AddEntityFrameworkOutbox<TrainingDbContext>(options =>
            {
                options.UseSqlServer();
                options.UseBusOutbox();
            });

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(host, virtualHost, rabbit =>
                {
                    rabbit.Username(username);
                    rabbit.Password(password);
                });
            });
        });

        return services;
    }
    public static IEndpointRouteBuilder MapTrainingProgramEndpoints(
        this IEndpointRouteBuilder app)
    {
        // Browse and create programs
        app.MapBrowsePublishedProgramsEndpoint();
        app.MapCreateTrainingProgramEndpoint();

        // Publish and archive programs
        app.MapArchiveTrainingProgramEndpoint();
        app.MapPublishTrainingProgramEndpoint();

        // Program recommendations
        app.MapGetProgramRecommendationsEndpoint();

        // Preview and select programs
        app.MapPreviewProgramSelectionEndpoint();
        app.MapSelectTrainingProgramEndpoint();
        app.MapSwitchTrainingProgramEndpoint();
        app.MapStopTrainingProgramEndpoint();

        // Active training program and flexible schedule
        app.MapGetActiveTrainingProgramForUserEndpoint();

        return app;
    }

    public static IEndpointRouteBuilder MapProgramWorkoutSlotEndpoints(
        this IEndpointRouteBuilder app)
    {
        app.MapCreateProgramWorkoutSlotEndpoint();

        return app;
    }

    public static IEndpointRouteBuilder MapWorkoutSessionEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapStartWorkoutSessionEndpoint();
        app.MapCompleteWorkoutSessionEndpoint();
        app.MapCancelWorkoutSessionEndpoint();
        return app;
    }
    public static IEndpointRouteBuilder MapSessionExerciseEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapRecordPerformedExerciseEndpoint();
        app.MapRecordSkippedExerciseEndpoint();
        return app;
    }

    public static IServiceCollection AddFitnessProfileClient(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.AddTransient<ForwardAuthorizationHandler>();

        services.AddHttpClient<IFitnessProfileClient, FitnessProfileClient>(
            client =>
            {
                var baseUrl = configuration["FitnessProfileService:BaseUrl"]
                    ?? throw new InvalidOperationException(
                        "FitnessProfileService:BaseUrl is missing.");

                client.BaseAddress = new Uri(baseUrl);

                client.Timeout = TimeSpan.FromSeconds(
                    configuration.GetValue<int>(
                        "FitnessProfileService:TimeoutSeconds", 5));
            })
            .AddHttpMessageHandler<ForwardAuthorizationHandler>();

        return services;
    }
}