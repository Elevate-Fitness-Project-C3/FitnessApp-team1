namespace PaymentService.Features.SubscriptionsFeature.DTOs
{
    public record SubscriptionPeriodDto(DateTime StartsAtUtc, DateTime ExpiresAtUtc);
}
