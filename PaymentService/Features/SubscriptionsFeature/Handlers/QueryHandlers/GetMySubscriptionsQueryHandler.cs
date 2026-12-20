using MediatR;
using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Enums;
using PaymentService.Domain.IRepositories;
using PaymentService.Features.SubscriptionsFeature.DTOs;
using PaymentService.Features.SubscriptionsFeature.Queries;
using PaymentService.Shared;

namespace PaymentService.Features.SubscriptionsFeature.Handlers.QueryHandlers
{
    public class GetMySubscriptionsQueryHandler
     : IRequestHandler<GetMySubscriptionsQuery, RequestResponse<List<MySubscriptionDto>>>
    {
        private readonly IGenericRepository<UserSubscription> _repo;
        private readonly TimeProvider _time;

        public GetMySubscriptionsQueryHandler(IGenericRepository<UserSubscription> repo, TimeProvider time)
        { _repo = repo; _time = time; }

        public async Task<RequestResponse<List<MySubscriptionDto>>> Handle(
            GetMySubscriptionsQuery q, CancellationToken ct)
        {
            var now = _time.GetUtcNow().UtcDateTime;

            var data = await _repo.GetAll().AsNoTracking()
                .Where(s => s.UserId == q.UserId)
                .OrderByDescending(s => s.ExpiresAtUtc)
                .Select(s => new MySubscriptionDto
                {
                    Id = s.Id,
                    PlanName = s.Plan.Name,      // navigation inside the same repo's query: one SQL join
                    Status = s.Status == SubscriptionStatus.Active && s.ExpiresAtUtc <= now
                        ? nameof(SubscriptionStatus.Expired)
                        : s.Status.ToString(),
                    StartsAtUtc = s.StartsAtUtc,
                    ExpiresAtUtc = s.ExpiresAtUtc
                })
                .ToListAsync(ct);

            return RequestResponse<List<MySubscriptionDto>>.Ok(data);
        }
    }
}
