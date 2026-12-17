using PaymentService.Features.SubscriptionPlansFeature.DTOs;
using PaymentService.Features.SubscriptionPlansFeature.ViewModels;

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
    }
}
