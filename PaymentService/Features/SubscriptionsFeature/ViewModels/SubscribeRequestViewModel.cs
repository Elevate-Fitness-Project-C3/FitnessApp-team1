namespace PaymentService.Features.SubscriptionsFeature.ViewModels
{
    public class SubscribeRequestViewModel
    {
        public Guid PlanId { get; set; }
        public string IdempotencyKey { get; set; } = string.Empty;
        public string? SimulateResult { get; set; }   // mock only: "Failed" simulates a declined payment
    }
}
