using MediatR;
using Microsoft.EntityFrameworkCore;
using ProgressService.Domain.Entities;
using ProgressService.Domain.IRepositories;
using ProgressService.Features.WorkoutHistoryFeature.DTOs;
using ProgressService.Features.WorkoutHistoryFeature.Queries;
using ProgressService.Mapping;
using ProgressService.Shared;

namespace ProgressService.Features.WorkoutHistoryFeature.Handlers
{
    public class GetWorkoutHistoryQueryHandler : IRequestHandler<GetWorkoutHistoryQuery, RequestResponse<PaginatedResult<WorkoutHistoryItemDto>>>
    {
        private readonly IGenericRepository<CompletedWorkoutRecord> _repository;

        public GetWorkoutHistoryQueryHandler(IGenericRepository<CompletedWorkoutRecord> repository)
            => _repository = repository;
        public async Task<RequestResponse<PaginatedResult<WorkoutHistoryItemDto>>> Handle(GetWorkoutHistoryQuery request, CancellationToken cancellationToken)
        {

            var pageIndex = Math.Max(request.PageIndex, 1);
            var pageSize = Math.Clamp(request.PageSize, 1, 50);


            var userWorkoutRecords = _repository.GetAll()
                .AsNoTracking()
                .Where(x => x.UserId == request.UserId);


            var totalCount = await userWorkoutRecords.CountAsync(cancellationToken);


            var paginatedRecords = await userWorkoutRecords
                .OrderByDescending(x => x.CompletedAtUtc)
                .ThenByDescending(x => x.Id)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);


            var items= paginatedRecords.Select(r => r.ToDto()).ToList();


            var page = PaginatedResult<WorkoutHistoryItemDto>.Create(items, totalCount, pageIndex, pageSize);
            return RequestResponse<PaginatedResult<WorkoutHistoryItemDto>>.Ok(page);
        }
    }
}
