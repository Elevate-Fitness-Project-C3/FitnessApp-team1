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
        public GetActiveSubscriptionQueryHandler(IGenericRepository<UserSubscription> repo) => _repo = repo;
        public async Task<RequestResponse<ActiveSubscriptionDto?>> Handle(GetActiveSubscriptionQuery request, CancellationToken cancellationToken)
        {
            var activeSubscription = await _repo.GetAll()
                .AsNoTracking()
                .Where(s => s.UserId == request.UserId && s.Status == SubscriptionStatus.Active)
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
