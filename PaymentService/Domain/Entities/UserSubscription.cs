using PaymentService.Domain.Common;
using PaymentService.Domain.Enums;

namespace PaymentService.Domain.Entities
{
    public class UserSubscription : BaseEntity
    {
        public Guid UserId { get; set; }          // logical ref → Identity (no FK)
        public Guid PlanId { get; set; }
        public SubscriptionStatus Status { get; set; }
        public DateTime StartsAtUtc { get; set; }
        public DateTime ExpiresAtUtc { get; set; }

        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
        public SubscriptionPlan Plan { get; set; } = null!;
    }
}
