using FitnessApp.Auth;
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
        var profile = app.MapGroup("/api/fitnessprofile")
            .RequireAuthorization();

        profile.MapPut("/trainingpreferences", async (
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

        profile.MapGet("/trainingpreferences", async (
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

        return app;
    }
}
