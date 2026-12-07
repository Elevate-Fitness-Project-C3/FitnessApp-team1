using TrainingService.Features.WorkoutExercises.CreateWorkoutExercise.Endpoints ;
using TrainingService.Features.WorkoutExercises.DeleteWorkoutExercise.Endpoints;
using TrainingService.Features.WorkoutExercises.GetWorkoutExercises.Endpoints;
using TrainingService.Features.WorkoutExercises.UpdateWorkoutExercise.Endpoints;

namespace TrainingService.Features.WorkoutExercises
{
    public static class WorkoutExerciseEndpointsExtensions
    {
        public static IEndpointRouteBuilder MapWorkoutExerciseEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapCreateExerciseToWorkoutEndpoint();
            app.MapGetWorkoutExercisesEndpoint();
            app.MapUpdateWorkoutExerciseEndpoint();
            app.MapDeleteWorkoutExerciseEndpoint();


            return app;
        }
    }
}
