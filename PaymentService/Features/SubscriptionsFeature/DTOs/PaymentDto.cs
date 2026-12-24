using PaymentService.Domain.Enums;

namespace PaymentService.Features.SubscriptionsFeature.DTOs
{
    public class PaymentDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid PlanId { get; set; }
        public decimal Amount { get; set; }
        public PaymentStatus Status { get; set; }
        public DateTime? PaidAtUtc { get; set; }

        public DateTime? GrantedStartsAtUtc { get; set; }
        public DateTime? GrantedExpiresAtUtc { get; set; }
    }
}
