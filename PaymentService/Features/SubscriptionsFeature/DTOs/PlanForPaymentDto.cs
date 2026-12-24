using PaymentService.Domain.Enums;

namespace PaymentService.Features.SubscriptionsFeature.DTOs
{
    public class PlanForPaymentDto
    {
        public Guid Id { get; set; }
        public AccessTier Tier { get; set; }
        public decimal Price { get; set; }
        public int DurationMonths { get; set; }
    }
}
