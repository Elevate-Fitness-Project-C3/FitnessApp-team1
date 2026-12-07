using TrainingService.Features.Workouts.CreateWorkout.Endpoints ;
using TrainingService.Features.Workouts.DeleteWorkout.Endpoints;
using TrainingService.Features.Workouts.GetAllWorkouts.Endpoints;
using TrainingService.Features.Workouts.GetWorkoutById.Endpoints;
using TrainingService.Features.Workouts.UpdateWorkout.Endpoints;

namespace TrainingService.Features.Workouts
{
    public static class WorkoutsEndpointsExtensions
    {
        public static IEndpointRouteBuilder MapWorkoutsEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapCreateWorkoutEndpoint();      
            app.MapGetWorkoutByIdEndpoint();      
            app.MapGetAllWorkoutsEndpoint();        
            app.MapUpdateWorkoutEndpoint();    
            app.MapDeleteWorkoutEndpoint();      

            return app;
        }
    }
}
