using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.Shared;
using TrainingService.Features.WorkoutTemplates.GetAllWorkouts.Dtos;
using TrainingService.Features.WorkoutTemplates.GetAllWorkouts.Queries;

namespace TrainingService.Features.WorkoutTemplates.GetAllWorkouts.Handlers
{
    public class GetAllWorkoutsHandler : IRequestHandler<GetAllWorkoutsQuery, RequestResponse<PagedResult<WorkoutDto>>>
    {
        private readonly IGenericRepository<WorkoutTemplate> _workoutRepo;

        public GetAllWorkoutsHandler(IGenericRepository<WorkoutTemplate> workoutRepo)
        {
            _workoutRepo = workoutRepo;
        }

        public async Task<RequestResponse<PagedResult<WorkoutDto>>> Handle(GetAllWorkoutsQuery request, CancellationToken cancellationToken)
        {
            var query = _workoutRepo.GetAll();

            if (!string.IsNullOrWhiteSpace(request.Title))
            {
                var title = request.Title.Trim().ToLower();
                query = query.Where(w => w.Title.ToLower().Contains(title));
            }

            if (request.Difficulty.HasValue)

                query = query.Where(w => w.Difficulty == request.Difficulty.Value);

            var pagedResult = await query   
                .OrderBy(w => w.Title)
                .ThenBy(w => w.Id)
                .Select(w => new WorkoutDto(
                    w.Id,
                    w.Title,
                    w.Description,
                    w.Difficulty,
                    w.EstimatedDurationMinutes
                )).ToPagedResultAsync(request.PageIndex, request.PageSize, cancellationToken);

            return RequestResponse<PagedResult<WorkoutDto>>.Ok(pagedResult, "Workouts retrieved successfully."); 
        }
    }
}
