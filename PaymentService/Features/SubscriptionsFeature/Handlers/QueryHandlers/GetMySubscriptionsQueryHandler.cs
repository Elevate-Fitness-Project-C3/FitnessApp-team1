using MediatR;
using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Enums;
using PaymentService.Domain.IRepositories;
using PaymentService.Features.SubscriptionsFeature.DTOs;
using PaymentService.Features.SubscriptionsFeature.Helpers;
using PaymentService.Features.SubscriptionsFeature.Queries;
using PaymentService.Shared;

namespace PaymentService.Features.SubscriptionsFeature.Handlers.QueryHandlers
{
    public class GetMySubscriptionsQueryHandler: IRequestHandler<GetMySubscriptionsQuery, RequestResponse<PagedResultDto<MySubscriptionDto>>>
    {
        private readonly IGenericRepository<UserSubscription> _repo;
        private readonly TimeProvider _time;

        public GetMySubscriptionsQueryHandler(IGenericRepository<UserSubscription> repo, TimeProvider time)
        {
            _repo = repo;
            _time = time;
        }

        public async Task<RequestResponse<PagedResultDto<MySubscriptionDto>>> Handle(
            GetMySubscriptionsQuery q, CancellationToken ct)
        {
            // Defensive bounds (the endpoint validates too)
            if (q.Page < 1 || q.Page > SubscriptionPaging.MaxPage ||
                q.PageSize < 1 || q.PageSize > SubscriptionPaging.MaxPageSize)
                return RequestResponse<PagedResultDto<MySubscriptionDto>>.Fail("Invalid paging values.", 400);

            var now = _time.GetUtcNow().UtcDateTime;

            var query = _repo.GetAll().AsNoTracking().Where(s => s.UserId == q.UserId);

            var total = await query.CountAsync(ct);

            var offset = (q.Page - 1) * q.PageSize;

            var items = await query
                .OrderByDescending(s => s.ExpiresAtUtc)
                .ThenByDescending(s => s.Id)          // deterministic order between pages
                .Skip(offset)
                .Take(q.PageSize)
                .Select(s => new MySubscriptionDto
                {
                    Id = s.Id,
                    PlanName = s.Plan.Name,
                    Status = s.Status == SubscriptionStatus.Active && s.ExpiresAtUtc <= now
                        ? nameof(SubscriptionStatus.Expired)
                        : s.Status.ToString(),
                    StartsAtUtc = s.StartsAtUtc,
                    ExpiresAtUtc = s.ExpiresAtUtc
                })
                .ToListAsync(ct);

            return RequestResponse<PagedResultDto<MySubscriptionDto>>.Ok(
                new PagedResultDto<MySubscriptionDto>(items, q.Page, q.PageSize, total));
        }
    }
}
