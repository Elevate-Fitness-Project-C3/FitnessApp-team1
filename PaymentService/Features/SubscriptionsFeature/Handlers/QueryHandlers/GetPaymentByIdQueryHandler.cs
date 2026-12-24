using MediatR;
using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.Entities;
using PaymentService.Domain.IRepositories;
using PaymentService.Features.SubscriptionsFeature.DTOs;
using PaymentService.Features.SubscriptionsFeature.Queries;
using PaymentService.Shared;

namespace PaymentService.Features.SubscriptionsFeature.Handlers.QueryHandlers
{
    public class GetPaymentByIdQueryHandler
     : IRequestHandler<GetPaymentByIdQuery, RequestResponse<PaymentDto?>>
    {
        private readonly IGenericRepository<PaymentTransaction> _repo;
        public GetPaymentByIdQueryHandler(IGenericRepository<PaymentTransaction> repo) => _repo = repo;

        public async Task<RequestResponse<PaymentDto?>> Handle(GetPaymentByIdQuery q, CancellationToken ct)
        {
            var p = await _repo.GetAll().AsNoTracking()
                .Where(x => x.Id == q.PaymentId)
                .Select(x => new PaymentDto
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    PlanId = x.PlanId,
                    Amount = x.Amount,
                    Status = x.Status,
                    PaidAtUtc = x.PaidAtUtc,
                    GrantedStartsAtUtc = x.GrantedStartsAtUtc,
                    GrantedExpiresAtUtc = x.GrantedExpiresAtUtc
                })
                .FirstOrDefaultAsync(ct);
            return RequestResponse<PaymentDto?>.Ok(p);
        }
    }
}
