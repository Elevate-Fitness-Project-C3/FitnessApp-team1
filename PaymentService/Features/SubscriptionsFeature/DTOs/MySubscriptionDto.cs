namespace PaymentService.Features.SubscriptionsFeature.DTOs
{
    public class MySubscriptionDto
    {
        public Guid Id { get; set; }
        public string PlanName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;   // Active / Expired / Cancelled (computed)
        public DateTime StartsAtUtc { get; set; }
        public DateTime ExpiresAtUtc { get; set; }
    }
}
