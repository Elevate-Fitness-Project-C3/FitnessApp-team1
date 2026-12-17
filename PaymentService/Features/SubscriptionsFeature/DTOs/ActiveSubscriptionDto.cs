namespace PaymentService.Features.SubscriptionsFeature.DTOs
{
    public class ActiveSubscriptionDto
    {
        public Guid Id { get; set; }
        public Guid PlanId { get; set; }
        public DateTime StartsAtUtc { get; set; }
        public DateTime ExpiresAtUtc { get; set; }
    }
}
