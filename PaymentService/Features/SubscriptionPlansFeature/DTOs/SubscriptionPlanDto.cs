using PaymentService.Domain.Enums;

namespace PaymentService.Features.SubscriptionPlansFeature.DTOs
{
    public class SubscriptionPlanDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public AccessTier Tier { get; set; }
        public decimal Price { get; set; }
        public int DurationMonths { get; set; }
        public bool IsActivatable { get; set; }
    }
}
