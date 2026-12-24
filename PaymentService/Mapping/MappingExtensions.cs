using PaymentService.Features.SubscriptionPlansFeature.DTOs;
using PaymentService.Features.SubscriptionPlansFeature.ViewModels;
using PaymentService.Features.SubscriptionsFeature.DTOs;
using PaymentService.Features.SubscriptionsFeature.ViewModels;

namespace PaymentService.Mapping
{
    public static class MappingExtensions
    {
        public static SubscriptionPlanViewModel ToViewModel(this SubscriptionPlanDto dto) => new()
        {
            Id = dto.Id,
            Name = dto.Name,
            Tier = dto.Tier.ToString(),
            Price = dto.Price,
            DurationMonths = dto.DurationMonths,
            IsActivatable = dto.IsActivatable,
            UnavailableReason = dto.IsActivatable ? null : "No payment is needed for this plan."
        };
        public static SubscriptionResultViewModel ToViewModel(this SubscriptionResultDto dto) => new()
        {
            PaymentId = dto.PaymentId,
            PaymentStatus = dto.PaymentStatus.ToString(),
            Amount = dto.Amount,
            SubscriptionStartsAtUtc = dto.SubscriptionStartsAtUtc,
            SubscriptionExpiresAtUtc = dto.SubscriptionExpiresAtUtc
        };

        public static MySubscriptionViewModel ToViewModel(this MySubscriptionDto dto) => new()
        {
            Id = dto.Id,
            PlanName = dto.PlanName,
            Status = dto.Status,
            StartsAtUtc = dto.StartsAtUtc,
            ExpiresAtUtc = dto.ExpiresAtUtc
        };

        public static PagedResultViewModel<MySubscriptionViewModel> ToViewModel(
    this PagedResultDto<MySubscriptionDto> dto) => new()
    {
        Items = dto.Items.Select(i => i.ToViewModel()).ToList(),
        Page = dto.Page,
        PageSize = dto.PageSize,
        TotalCount = dto.TotalCount,
        TotalPages = dto.TotalPages
    };
    }
}
