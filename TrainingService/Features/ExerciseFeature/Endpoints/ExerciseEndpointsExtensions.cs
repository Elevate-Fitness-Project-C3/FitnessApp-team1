namespace TrainingService.Features.ExerciseFeature.Endpoints;

public static class ExerciseEndpointsExtensions
{
    public static IEndpointRouteBuilder MapExercisesEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapCreateExerciseEndpoint();
        app.MapBrowseExercisesEndpoint();
        app.MapGetExerciseByIdEndpoint();
        app.MapUpdateExerciseDescriptionEndpoint();
        app.MapDeactivateExerciseEndpoint();
        return app;
    }
}
