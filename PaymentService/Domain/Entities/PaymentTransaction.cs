using PaymentService.Domain.Common;
using PaymentService.Domain.Enums;

namespace PaymentService.Domain.Entities
{
    public class PaymentTransaction : BaseEntity
    {
        public Guid UserId { get; set; }          // logical ref → Identity (no FK)
        public Guid PlanId { get; set; }
        public decimal Amount { get; set; }
        public PaymentStatus Status { get; set; }
        public string IdempotencyKey { get; set; } = string.Empty;
        public DateTime? PaidAtUtc { get; set; }  // null until the payment succeeds

        public DateTime? GrantedStartsAtUtc { get; set; }
        public DateTime? GrantedExpiresAtUtc { get; set; }
        public SubscriptionPlan Plan { get; set; } = null!;
    }
}
