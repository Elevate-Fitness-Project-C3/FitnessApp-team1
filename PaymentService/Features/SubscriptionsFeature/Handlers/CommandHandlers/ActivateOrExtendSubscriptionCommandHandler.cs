using MediatR;
using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Enums;
using PaymentService.Domain.IRepositories;
using PaymentService.Features.SubscriptionsFeature.Commands;
using PaymentService.Shared;

namespace PaymentService.Features.SubscriptionsFeature.Handlers.CommandHandlers
{
    public class ActivateOrExtendSubscriptionCommandHandler : IRequestHandler<ActivateOrExtendSubscriptionCommand, RequestResponse>
    {
        private readonly IGenericRepository<UserSubscription> _repo;
        public ActivateOrExtendSubscriptionCommandHandler(IGenericRepository<UserSubscription> repo) => _repo = repo;
        public async Task<RequestResponse> Handle(ActivateOrExtendSubscriptionCommand request, CancellationToken cancellationToken)
        {
            //1.Get the current active subscription for the user, if any :
            var currentSubscription = await _repo.GetAll()
                .Where(s => s.UserId == request.UserId && s.Status == SubscriptionStatus.Active)
                .FirstOrDefaultAsync(cancellationToken);

            //2. If there is no active subscription, create a new one with the specified plan and duration :
            if (currentSubscription is null)
            {
                _repo.Add(new UserSubscription
                {
                    Id = Guid.NewGuid(),
                    UserId = request.UserId,
                    PlanId = request.PlanId,
                    Status = SubscriptionStatus.Active,
                    StartsAtUtc = request.NowUtc,
                    ExpiresAtUtc = request.NowUtc.AddMonths(request.DurationMonths)
                });
                return RequestResponse.Ok();
            }

            //3. If there is an active subscription, extend its expiration date by the specified duration and update the plan if necessary :
            if (currentSubscription.ExpiresAtUtc > request.NowUtc)
            {
                currentSubscription.ExpiresAtUtc = currentSubscription.ExpiresAtUtc.AddMonths(request.DurationMonths);
                currentSubscription.PlanId = request.PlanId;
            }
            else
            {
                //4. If the current subscription has expired, create a new subscription with the specified plan and duration :
                currentSubscription.PlanId = request.PlanId;
                currentSubscription.StartsAtUtc = request.NowUtc;
                currentSubscription.ExpiresAtUtc = request.NowUtc.AddMonths(request.DurationMonths);
            }

            return RequestResponse.Ok();
        }
    }
}
