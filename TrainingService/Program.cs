
using FitnessApp.Auth;
using Microsoft.EntityFrameworkCore;
using TrainingService.Extensions;
using TrainingService.Features.ExerciseFeature.Endpoints;
using TrainingService.Features.ProgramWorkoutSlotFeature.CreateProgramWorkoutSlot.Endpoints;
using TrainingService.Features.TrainingPrograms;
using TrainingService.Features.WorkoutExercises;
using TrainingService.Features.WorkoutTemplates;
using TrainingService.Features.WorkoutSessionFeature.CreateWorkoutSession.Endpoints;
using TrainingService.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

if (!builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddSqlServerConfiguration(
        builder.Configuration);
}

builder.Services.AddInfrastructureServices();
builder.Services.AddMediatRConfiguration();
builder.Services.AddMassTransitConfiguration(builder.Configuration);
builder.Services.AddFitnessAuth(builder.Configuration);

//fitness profile client
builder.Services.AddFitnessProfileClient(builder.Configuration);


var app = builder.Build();

if (!app.Environment.IsEnvironment("Testing") &&
    app.Configuration.GetValue<bool>(
        "Database:ApplyMigrationsOnStartup"))
{
    await using var migrationScope =
        app.Services.CreateAsyncScope();

    var dbContext = migrationScope.ServiceProvider
        .GetRequiredService<TrainingDbContext>();

    app.Logger.LogInformation(
        "Applying TrainingService database migrations...");

    await dbContext.Database.MigrateAsync();

    app.Logger.LogInformation(
        "TrainingService database migrations applied.");
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "Fitness API v1");
    });
}

app.UseAuthentication();
app.UseAuthorization();

app.MapExercisesEndpoints();
app.MapWorkoutsEndpoints();
app.MapWorkoutExerciseEndpoints();
app.MapTrainingProgramEndpoints();
app.MapCreateProgramWorkoutSlotEndpoint();
app.MapWorkoutSessionEndpoints();
app.MapSessionExerciseEndpoints();



app.Run();

public partial class Program;
