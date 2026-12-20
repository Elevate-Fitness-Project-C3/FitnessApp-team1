using PaymentService.Domain.Enums;

namespace PaymentService.Features.SubscriptionsFeature.Helpers
{
    public static class MockPaymentProvider
    {
        public static PaymentStatus Charge(string? simulateResult)
            => string.Equals(simulateResult, nameof(PaymentStatus.Failed), StringComparison.OrdinalIgnoreCase)
                ? PaymentStatus.Failed
                : PaymentStatus.Succeeded;
    }
}
