using MediatR;
using PaymentService.Domain.Enums;
using PaymentService.Shared;

namespace PaymentService.Features.SubscriptionsFeature.Commands
{
    public record CompletePaymentCommand(
        Guid PaymentId,
        PaymentStatus Result,
        DateTime NowUtc,
        DateTime? GrantedStartsAtUtc,
        DateTime? GrantedExpiresAtUtc) : IRequest<RequestResponse>;
}
