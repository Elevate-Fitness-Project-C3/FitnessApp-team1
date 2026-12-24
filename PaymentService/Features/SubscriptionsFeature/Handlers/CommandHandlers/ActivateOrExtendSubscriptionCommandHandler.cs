using MediatR;
using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Enums;
using PaymentService.Domain.IRepositories;
using PaymentService.Features.SubscriptionsFeature.Commands;
using PaymentService.Features.SubscriptionsFeature.DTOs;
using PaymentService.Shared;

namespace PaymentService.Features.SubscriptionsFeature.Handlers.CommandHandlers
{
    public class ActivateOrExtendSubscriptionCommandHandler
    : IRequestHandler<ActivateOrExtendSubscriptionCommand, RequestResponse<SubscriptionPeriodDto>>
    {
        private readonly IGenericRepository<UserSubscription> _repo;
        public ActivateOrExtendSubscriptionCommandHandler(IGenericRepository<UserSubscription> repo) => _repo = repo;

        public async Task<RequestResponse<SubscriptionPeriodDto>> Handle(
            ActivateOrExtendSubscriptionCommand request, CancellationToken cancellationToken)
        {
            var current = await _repo.GetAll()
                .Where(s => s.UserId == request.UserId && s.Status == SubscriptionStatus.Active)
                .FirstOrDefaultAsync(cancellationToken);

            // 1. No subscription yet: create one
            if (current is null)
            {
                var created = new UserSubscription
                {
                    Id = Guid.NewGuid(),
                    UserId = request.UserId,
                    PlanId = request.PlanId,
                    Status = SubscriptionStatus.Active,
                    StartsAtUtc = request.NowUtc,
                    ExpiresAtUtc = request.NowUtc.AddMonths(request.DurationMonths)
                };
                _repo.Add(created);
                return RequestResponse<SubscriptionPeriodDto>.Ok(new SubscriptionPeriodDto(created.StartsAtUtc, created.ExpiresAtUtc));
            }

            // 2. Still valid: extend from the current expiry (early renewal loses no days)
            if (current.ExpiresAtUtc > request.NowUtc)
            {
                current.ExpiresAtUtc = current.ExpiresAtUtc.AddMonths(request.DurationMonths);
                current.PlanId = request.PlanId;
                _repo.SaveInclude(current,
                    nameof(UserSubscription.ExpiresAtUtc), nameof(UserSubscription.PlanId));
            }
            // 3. Expired: restart from now
            else
            {
                current.StartsAtUtc = request.NowUtc;
                current.ExpiresAtUtc = request.NowUtc.AddMonths(request.DurationMonths);
                current.PlanId = request.PlanId;
                _repo.SaveInclude(current,
                    nameof(UserSubscription.StartsAtUtc), nameof(UserSubscription.ExpiresAtUtc),
                    nameof(UserSubscription.PlanId));
            }

            return RequestResponse<SubscriptionPeriodDto>.Ok(new SubscriptionPeriodDto(current.StartsAtUtc, current.ExpiresAtUtc));
        }
    }
}
