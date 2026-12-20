namespace PaymentService.Features.SubscriptionsFeature.ViewModels
{
    public class MySubscriptionViewModel
    {
        public Guid Id { get; set; }
        public string PlanName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime StartsAtUtc { get; set; }
        public DateTime ExpiresAtUtc { get; set; }
    }
}
