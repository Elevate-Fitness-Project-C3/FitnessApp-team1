using PaymentService.Domain.Enums;

namespace PaymentService.Features.SubscriptionsFeature.Helpers
{
    public static class MockPaymentProvider
    {
        // Explicit allow-list: only Succeeded / Failed (or null = Succeeded) are supported.
        // Anything else is rejected by the caller instead of being silently approved.
        public static bool TryCharge(string? simulateResult, out PaymentStatus status)
        {
            if (simulateResult is null ||
                string.Equals(simulateResult, nameof(PaymentStatus.Succeeded), StringComparison.OrdinalIgnoreCase))
            {
                status = PaymentStatus.Succeeded;
                return true;
            }
            if (string.Equals(simulateResult, nameof(PaymentStatus.Failed), StringComparison.OrdinalIgnoreCase))
            {
                status = PaymentStatus.Failed;
                return true;
            }
            status = default;
            return false;
        }
    }
}
