using MediatR;
using PaymentService.Features.SubscriptionsFeature.DTOs;
using PaymentService.Shared;

namespace PaymentService.Features.SubscriptionsFeature.Queries
{
    public record GetPaymentByIdempotencyKeyQuery(string IdempotencyKey) : IRequest<RequestResponse<PaymentDto?>>;
}
