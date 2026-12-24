using MediatR;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Enums;
using PaymentService.Domain.IRepositories;
using PaymentService.Features.SubscriptionsFeature.DTOs;
using PaymentService.Features.SubscriptionsFeature.Queries;
using PaymentService.Shared;

namespace PaymentService.Features.SubscriptionsFeature.Handlers.QueryHandlers
{
    public class GetActiveSubscriptionQueryHandler : IRequestHandler<GetActiveSubscriptionQuery, RequestResponse<ActiveSubscriptionDto?>>
    {
        private readonly IGenericRepository<UserSubscription> _repo;
        private readonly TimeProvider _time;

        public GetActiveSubscriptionQueryHandler(IGenericRepository<UserSubscription> repo, TimeProvider time)
        {
            _repo = repo;
            _time = time;
        }
        public async Task<RequestResponse<ActiveSubscriptionDto?>> Handle(GetActiveSubscriptionQuery request, CancellationToken cancellationToken)
        {
            var now = _time.GetUtcNow().UtcDateTime;
            var activeSubscription = await _repo.GetAll()
                .AsNoTracking()
                .Where(s => s.UserId == request.UserId
                     && s.Status == SubscriptionStatus.Active
                     && s.StartsAtUtc <= now
                     && s.ExpiresAtUtc > now)
                .Select(s => new ActiveSubscriptionDto
                {
                    Id = s.Id,
                    PlanId = s.PlanId,
                    StartsAtUtc = s.StartsAtUtc,
                    ExpiresAtUtc = s.ExpiresAtUtc
                })
                .FirstOrDefaultAsync(cancellationToken);

            return RequestResponse<ActiveSubscriptionDto?>.Ok(activeSubscription);
        }
    }
}
