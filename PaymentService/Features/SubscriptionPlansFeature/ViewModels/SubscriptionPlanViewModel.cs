namespace PaymentService.Features.SubscriptionPlansFeature.ViewModels
{
    public class SubscriptionPlanViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Tier { get; set; } = string.Empty;   // "Free" / "Premium" as text
        public decimal Price { get; set; }
        public int DurationMonths { get; set; }
        public bool IsActivatable { get; set; }
        public string? UnavailableReason { get; set; }
    }
}
