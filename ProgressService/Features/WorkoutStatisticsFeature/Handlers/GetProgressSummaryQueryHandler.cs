using MediatR;
using Microsoft.EntityFrameworkCore;
using ProgressService.Domain.Entities;
using ProgressService.Domain.IRepositories;
using ProgressService.Features.WorkoutStatisticsFeature.DTOs;
using ProgressService.Features.WorkoutStatisticsFeature.Queries;
using ProgressService.Shared;

namespace ProgressService.Features.WorkoutStatisticsFeature.Handlers
{
    public class GetProgressSummaryQueryHandler : IRequestHandler<GetProgressSummaryQuery, RequestResponse<ProgressSummaryDto>>
    {
        private readonly IGenericRepository<CompletedWorkoutRecord> _repository;

        public GetProgressSummaryQueryHandler(IGenericRepository<CompletedWorkoutRecord> repository)
            => _repository = repository;
        public async Task<RequestResponse<ProgressSummaryDto>> Handle(GetProgressSummaryQuery request, CancellationToken cancellationToken)
        {
            //1. Get all completed workout records for the user :
            var summary = await _repository.GetAll()
                .AsNoTracking()
                .Where(x => x.UserId == request.UserId)
                .GroupBy(x => x.UserId)
                .Select(g => new
                {
                    Total = g.Count(),
                    Last = (DateTime?)g.Max(x => x.CompletedAtUtc)
                })
                .FirstOrDefaultAsync(cancellationToken);

            var dto = new ProgressSummaryDto
            {
                TotalCompletedWorkouts = summary?.Total ?? 0,
                LastWorkoutAtUtc = summary?.Last
            };

            return RequestResponse<ProgressSummaryDto>.Ok(dto);
        }
    }
}
