using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.Common.WorkoutSessions.HasInProgressWorkoutSession.Queries;
using TrainingService.Features.Shared;

namespace TrainingService.Features.Common.WorkoutSessions.HasInProgressWorkoutSession.Handlers
{
    public class HasInProgressWorkoutSessionQueryHandler : IRequestHandler<HasInProgressWorkoutSessionQuery, RequestResponse<bool>>
    {
        private readonly IGenericRepository<WorkoutSession> _sessionRepo;

        public HasInProgressWorkoutSessionQueryHandler(
            IGenericRepository<WorkoutSession> sessionRepo)
        {
            _sessionRepo = sessionRepo;
        }

        public async Task<RequestResponse<bool>> Handle(
            HasInProgressWorkoutSessionQuery request, CancellationToken cancellationToken)
        {
            var hasInProgress = await _sessionRepo.GetAll()
                .AnyAsync(s => s.UserId == request.UserId
                            && s.Status == SessionStatus.InProgress,
                         cancellationToken);

            return RequestResponse<bool>.Ok(hasInProgress);
        }
    }
}
