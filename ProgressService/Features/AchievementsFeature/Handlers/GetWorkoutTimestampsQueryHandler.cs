using MediatR;
using Microsoft.EntityFrameworkCore;
using ProgressService.Domain.Entities;
using ProgressService.Domain.IRepositories;
using ProgressService.Features.AchievementsFeature.Queries;
using ProgressService.Shared;

namespace ProgressService.Features.AchievementsFeature.Handlers
{
    /// Handler for the GetWorkoutTimestampsQuery. Retrieves a list of timestamps for completed workouts for a specific user.
    public class GetWorkoutTimestampsQueryHandler : IRequestHandler<GetWorkoutTimestampsQuery, RequestResponse<List<DateTime>>>
    {
        private readonly IGenericRepository<CompletedWorkoutRecord> _repo;
        public GetWorkoutTimestampsQueryHandler(IGenericRepository<CompletedWorkoutRecord> repo) => _repo = repo;
        public async Task<RequestResponse<List<DateTime>>> Handle(GetWorkoutTimestampsQuery request, CancellationToken cancellationToken)
        {
           var date = await _repo.GetAll()
                .AsNoTracking()
                .Where(x => x.UserId == request.UserId)
                .Select(x => x.CompletedAtUtc)
                .ToListAsync(cancellationToken);

            return RequestResponse<List<DateTime>>.Ok(date);
        }
    }
}
