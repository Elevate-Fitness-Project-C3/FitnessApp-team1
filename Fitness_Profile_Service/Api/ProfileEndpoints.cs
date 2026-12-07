using System.Text.Json;
using FitnessApp.Auth;
using FitnessProfileService.Domain.Enums;
using FitnessProfileService.Application;
using FitnessProfileService.Application.Commands;
using FitnessProfileService.Application.DTOs;
using FitnessProfileService.Application.Queries;
using FluentValidation;
using MediatR;

namespace FitnessProfileService.Api;

public static class ProfileEndpoints
{
    public static IEndpointRouteBuilder MapProfileEndpoints(this IEndpointRouteBuilder app)
    {
        var fitnessProfile = app.MapGroup("/api/fitnessprofile")
            .RequireAuthorization();

        fitnessProfile.MapPut("/trainingpreferences", async (
            UpdateTrainingPreferencesRequest request,
            ISender sender,
            IValidator<UpdateTrainingPreferencesCommand> validator,
            CancellationToken cancellationToken) =>
        {
            var command = new UpdateTrainingPreferencesCommand(request);
            var validation = await validator.ValidateAsync(command, cancellationToken);
            if (!validation.IsValid)
            {
                var errors = validation.Errors
                    .GroupBy(error => error.PropertyName)
                    .ToDictionary(
                        group => group.Key,
                        group => group.Select(error => error.ErrorMessage).ToArray());

                return Results.ValidationProblem(errors);
            }

            var response = await sender.Send(command, cancellationToken);
            return response is null
                ? Results.NotFound()
                : Results.Ok(response);
        });

        fitnessProfile.MapGet("/trainingpreferences", async (
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var response = await sender.Send(
                new GetTrainingPreferencesQuery(),
                cancellationToken);

            return response is null
                ? Results.NotFound()
                : Results.Ok(response);
        });

        var profile = app.MapGroup("/api/profile").RequireAuthorization();

        profile.MapPost("/onboarding", async (
            OnboardingRequest request,
            ProfileService service,
            ICurrentUser current,
            TimeProvider clock,
            CancellationToken ct) =>
        {
            var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
            var validation = OnboardingValidator.Validate(request, today);
            if (!validation.IsValid)
                return Results.BadRequest(new { error = validation.Code, detail = validation.Detail });

            var result = await service.OnboardAsync(current.UserId, request, ct);
            return result.Status == ProfileChangeStatus.Conflict
                ? Results.Conflict(new { error = result.Code, detail = result.Detail })
                : Results.Created("/api/profile/me", result.Profile);
        })
        .WithName("CompleteOnboarding");

        profile.MapGet("/dev-check", (ICurrentUser current) =>
            Results.Ok(new { userId = current.UserId, isAdmin = current.IsAdmin }))
            .WithName("ProfileDevCheck");

        profile.MapGet("/status", async (ProfileService service, ICurrentUser current, CancellationToken ct) =>
            Results.Ok(new
            {
                status = "ok",
                userId = current.UserId,
                onboardingCompleted = await service.IsCompletedAsync(current.UserId, ct)
            }))
            .WithName("GetProfileStatus");

        profile.MapGet(string.Empty, async (ProfileService service, ICurrentUser current, CancellationToken ct) =>
        {
            var result = await service.GetProfileAsync(current.UserId, ct);
            return result is null
                ? Results.NotFound()
                : Results.Ok(result);
        })
        .RequireCompletedOnboarding()
        .WithName("GetMyProfileDetails");

        profile.MapPatch(string.Empty, async (
            UpdateProfileRequest request,
            ProfileService service,
            ICurrentUser current,
            TimeProvider clock,
            CancellationToken ct) =>
        {
            var errors = new Dictionary<string, string[]>();
            var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);

            Gender? gender = null;
            if (TryGetString(request.Gender, "gender", errors, out var genderText))
            {
                if (OnboardingValidator.ParseEnum<Gender>(genderText, out var parsed, out var error))
                    gender = parsed;
                else
                    errors["gender"] = [error!];
            }

            DateOnly? dateOfBirth = null;
            if (TryGetString(request.DateOfBirth, "dateOfBirth", errors, out var dateOfBirthText))
            {
                if (OnboardingValidator.TryParseDateOfBirth(dateOfBirthText, today, out var parsed, out var error))
                    dateOfBirth = parsed;
                else
                    errors["dateOfBirth"] = [error!];
            }

            FitnessGoal? primaryFitnessGoal = null;
            if (TryGetString(request.PrimaryFitnessGoal, "primaryFitnessGoal", errors, out var goalText))
            {
                if (OnboardingValidator.ParseEnum<FitnessGoal>(goalText, out var parsed, out var error))
                    primaryFitnessGoal = parsed;
                else
                    errors["primaryFitnessGoal"] = [error!];
            }

            PhysicalActivityLevel? physicalActivityLevel = null;
            if (TryGetString(request.PhysicalActivityLevel, "physicalActivityLevel", errors, out var activityText))
            {
                if (OnboardingValidator.ParseEnum<PhysicalActivityLevel>(activityText, out var parsed, out var error))
                    physicalActivityLevel = parsed;
                else
                    errors["physicalActivityLevel"] = [error!];
            }

            if (errors.Count == 0
                && gender is null
                && dateOfBirth is null
                && primaryFitnessGoal is null
                && physicalActivityLevel is null)
            {
                errors["request"] = ["At least one profile field must be provided."];
            }

            if (errors.Count > 0)
                return Results.ValidationProblem(errors);

            var result = await service.UpdatePersonalAsync(
                current.UserId,
                gender,
                dateOfBirth,
                primaryFitnessGoal,
                physicalActivityLevel,
                ct);

            return result is null
                ? Results.NotFound()
                : Results.Ok(result);
        })
        .RequireCompletedOnboarding()
        .WithName("UpdateMyProfile");

        MapMeasurementRead(profile.MapGet("/measurements", async (
            ProfileService service,
            ICurrentUser current,
            CancellationToken ct)
            => Results.Ok(await service.GetMeasurementsAsync(current.UserId, ct))));

        MapMeasurementCreate(profile.MapPost("/measurements", async (
            MeasurementRequest request,
            ProfileService service,
            ICurrentUser current,
            CancellationToken ct) =>
        {
            var errors = new Dictionary<string, string[]>();
            AddMeasurementErrors(request.HeightCm, request.WeightKg, errors);
            if (errors.Count > 0)
                return Results.ValidationProblem(errors);

            var created = await service.AddMeasurementAsync(current.UserId, request, ct);
            return Results.Created($"/api/profile/measurements/{created.MeasurementId}", created);
        }));

        var own = profile.MapGroup("/me");

        own.MapGet("/", async (ProfileService service, ICurrentUser current, CancellationToken ct) =>
        {
            var result = await service.GetProfileAsync(current.UserId, ct);
            return result is null
                ? Results.NotFound()
                : Results.Ok(result);
        })
        .RequireCompletedOnboarding()
        .WithName("GetMyProfile");

        own.MapGet("/measurements", async (ProfileService service, ICurrentUser current, CancellationToken ct)
            => Results.Ok(await service.GetMeasurementsAsync(current.UserId, ct)))
            .RequireCompletedOnboarding()
            .WithName("GetMyMeasurements");

        own.MapPost("/measurements", async (
            MeasurementRequest request,
            ProfileService service,
            ICurrentUser current,
            CancellationToken ct) =>
        {
            var validation = OnboardingValidator.ValidateMeasurement(request.HeightCm, request.WeightKg);
            if (!validation.IsValid)
                return Results.BadRequest(new { error = validation.Code, detail = validation.Detail });

            var created = await service.AddMeasurementAsync(current.UserId, request, ct);
            return Results.Created($"/api/profile/me/measurements/{created.MeasurementId}", created);
        })
        .RequireCompletedOnboarding()
        .WithName("AddMyMeasurement");

        return app;
    }

    private static RouteHandlerBuilder MapMeasurementRead(RouteHandlerBuilder builder)
        => builder.RequireCompletedOnboarding();

    private static RouteHandlerBuilder MapMeasurementCreate(RouteHandlerBuilder builder)
        => builder.RequireCompletedOnboarding();

    private static bool TryGetString(
        JsonElement? element,
        string field,
        IDictionary<string, string[]> errors,
        out string? value)
    {
        value = null;

        if (element is not { } json || json.ValueKind == JsonValueKind.Null)
            return false;

        if (json.ValueKind != JsonValueKind.String)
        {
            errors[field] = [$"{field} must be a string value."];
            return false;
        }

        value = json.GetString();
        return true;
    }

    private static void AddMeasurementErrors(
        decimal? heightCm,
        decimal? weightKg,
        IDictionary<string, string[]> errors)
    {
        var height = OnboardingValidator.CheckHeight(heightCm);
        if (!height.IsValid)
            errors["heightCm"] = [height.Detail!];

        var weight = OnboardingValidator.CheckWeight(weightKg);
        if (!weight.IsValid)
            errors["weightKg"] = [weight.Detail!];
    }
}
