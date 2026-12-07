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

            var UserRecords = _repository.GetAll()
                .AsNoTracking()
                .Where(x => x.UserId == request.UserId);


            var totalCompletedWorkouts = await UserRecords.CountAsync(cancellationToken);


            var lastWorkoutAt = await UserRecords.MaxAsync(x => (DateTime?)x.CompletedAtUtc, cancellationToken);


            var summaryDto = new ProgressSummaryDto
            {
                TotalCompletedWorkouts = totalCompletedWorkouts,
                LastWorkoutAtUtc = lastWorkoutAt
            };

            return RequestResponse<ProgressSummaryDto>.Ok(summaryDto);
        }
    }
}
