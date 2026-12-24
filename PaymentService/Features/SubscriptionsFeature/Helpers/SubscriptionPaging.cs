namespace PaymentService.Features.SubscriptionsFeature.Helpers
{
    public static class SubscriptionPaging
    {
        public const int DefaultPageSize = 20;
        public const int MaxPageSize = 50;
        public const int MaxPage = 10_000;   // keeps (page - 1) * pageSize far from int overflow
    }
}
