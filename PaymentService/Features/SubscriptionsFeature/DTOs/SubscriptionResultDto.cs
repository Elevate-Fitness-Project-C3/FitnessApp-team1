using PaymentService.Domain.Enums;

namespace PaymentService.Features.SubscriptionsFeature.DTOs
{
    public class SubscriptionResultDto
    {
        public Guid PaymentId { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public decimal Amount { get; set; }
        public DateTime? SubscriptionStartsAtUtc { get; set; }
        public DateTime? SubscriptionExpiresAtUtc { get; set; }
    }
}
