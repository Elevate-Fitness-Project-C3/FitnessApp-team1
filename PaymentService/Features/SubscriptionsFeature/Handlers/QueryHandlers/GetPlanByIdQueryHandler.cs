using MediatR;
using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.Entities;
using PaymentService.Domain.IRepositories;
using PaymentService.Features.SubscriptionsFeature.DTOs;
using PaymentService.Features.SubscriptionsFeature.Queries;
using PaymentService.Shared;

namespace PaymentService.Features.SubscriptionsFeature.Handlers.QueryHandlers
{
    public class GetPlanByIdQueryHandler : IRequestHandler<GetPlanByIdQuery, RequestResponse<PlanForPaymentDto?>>
    {
        private readonly IGenericRepository<SubscriptionPlan> _repo;
        public GetPlanByIdQueryHandler(IGenericRepository<SubscriptionPlan> repo) => _repo = repo;
        public async Task<RequestResponse<PlanForPaymentDto?>> Handle(GetPlanByIdQuery request, CancellationToken cancellationToken)
        {
            var plan= await _repo.GetAll()
                .AsNoTracking()
                .Where(p => p.Id == request.PlanId && p.IsActive)
                .Select(p => new PlanForPaymentDto
                {
                    Id = p.Id,
                    Tier = p.Tier,
                    Price = p.Price,
                    DurationMonths = p.DurationMonths
                })
                .FirstOrDefaultAsync(cancellationToken);

            return  RequestResponse<PlanForPaymentDto?>.Ok(plan);
        }
    }
}
