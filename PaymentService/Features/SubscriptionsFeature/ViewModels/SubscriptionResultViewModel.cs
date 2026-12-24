namespace PaymentService.Features.SubscriptionsFeature.ViewModels
{
    public class SubscriptionResultViewModel
    {
        public Guid PaymentId { get; set; }
        public string PaymentStatus { get; set; } = string.Empty;   // "Succeeded" / "Failed"
        public decimal Amount { get; set; }
        public DateTime? SubscriptionStartsAtUtc { get; set; }
        public DateTime? SubscriptionExpiresAtUtc { get; set; }
        public string Note { get; set; } = "Mock payment: no real card processing.";   // AC04
    }
}
