using TrainingService.Features.WorkoutTemplates.CreateWorkout.Endpoints ;
using TrainingService.Features.WorkoutTemplates.DeleteWorkout.Endpoints;
using TrainingService.Features.WorkoutTemplates.GetAllWorkouts.Endpoints;
using TrainingService.Features.WorkoutTemplates.GetWorkoutById.Endpoints;
using TrainingService.Features.WorkoutTemplates.UpdateWorkout.Endpoints;

namespace TrainingService.Features.WorkoutTemplates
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
