using MediatR;
using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Enums;
using PaymentService.Domain.IRepositories;
using PaymentService.Features.SubscriptionPlansFeature.DTOs;
using PaymentService.Features.SubscriptionPlansFeature.Queries;
using PaymentService.Shared;

namespace PaymentService.Features.SubscriptionPlansFeature.Handlers
{
    public class GetActivePlansQueryHandler : IRequestHandler<GetActivePlansQuery, RequestResponse<List<SubscriptionPlanDto>>>
    {
        private readonly IGenericRepository<SubscriptionPlan> _repo;
        public GetActivePlansQueryHandler(IGenericRepository<SubscriptionPlan> repo) => _repo = repo;
        public async Task<RequestResponse<List<SubscriptionPlanDto>>> Handle(GetActivePlansQuery request, CancellationToken cancellationToken)
        {
            var data = await _repo.GetAll()
                .AsNoTracking()
                .Where(p => p.IsActive)
                .OrderBy(p => p.Tier)
                .ThenBy(p => p.Price)
                .Select( p => new SubscriptionPlanDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Tier = p.Tier,
                    Price = p.Price,
                    DurationMonths = p.DurationMonths,
                    // AC02: no billing in the MVP, so only Free can be activated
                    IsActivatable = p.Tier == AccessTier.Free

                }).ToListAsync(cancellationToken);

            return RequestResponse<List<SubscriptionPlanDto>>.Ok(data);
        }
    }
}
