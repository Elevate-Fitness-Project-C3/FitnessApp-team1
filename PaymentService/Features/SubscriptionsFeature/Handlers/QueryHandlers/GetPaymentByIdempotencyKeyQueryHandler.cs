using MediatR;
using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.Entities;
using PaymentService.Domain.IRepositories;
using PaymentService.Features.SubscriptionsFeature.DTOs;
using PaymentService.Features.SubscriptionsFeature.Queries;
using PaymentService.Shared;

namespace PaymentService.Features.SubscriptionsFeature.Handlers.QueryHandlers
{
    public class GetPaymentByIdempotencyKeyQueryHandler : IRequestHandler<GetPaymentByIdempotencyKeyQuery, RequestResponse<PaymentDto?>>
    {
        private readonly IGenericRepository<PaymentTransaction> _repo;
        public GetPaymentByIdempotencyKeyQueryHandler(IGenericRepository<PaymentTransaction> repo) => _repo = repo;
        public async Task<RequestResponse<PaymentDto?>> Handle(GetPaymentByIdempotencyKeyQuery request, CancellationToken cancellationToken)
        {
            var payment = await _repo.GetAll()
                .AsNoTracking()
                .Where(p => p.IdempotencyKey == request.IdempotencyKey)
                .Select(p => new PaymentDto
                {
                    Id = p.Id,
                    UserId = p.UserId,
                    PlanId = p.PlanId,
                    Amount = p.Amount,
                    Status = p.Status,
                    PaidAtUtc = p.PaidAtUtc
                })
                .FirstOrDefaultAsync(cancellationToken);

            return RequestResponse<PaymentDto?>.Ok(payment);
        }
    }
}
