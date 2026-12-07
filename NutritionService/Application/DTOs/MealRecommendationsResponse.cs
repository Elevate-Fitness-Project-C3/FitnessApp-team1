using NutritionService.Domain.Enums;

namespace NutritionService.Application.DTOs;

public record MealRecommendationDto(
    Guid Id,
    string Name,
    MealType Type,
    int Calories,
    decimal ProteinGrams,
    string SuitabilityLabel,
    string Reason
);

public record MealRecommendationsResponse(
    bool IsPersonalized,
    NutritionGoal? Goal,
    int? DailyTargetCalories,
    string Units,
    string Status,
    string Message,
    string PortionGuidance,
    string Disclaimer,
    IReadOnlyList<MealRecommendationDto> Items,
    int Page,
    int PageSize,
    int TotalCount
)
{
    public const string DefaultUnits = "kcal/day";
    public const string PersonalizedStatus = "Personalized";
    public const string CatalogFallbackStatus = "CatalogFallback";
    public const string DefaultPortionGuidance =
        "Suggestions are ranked as a per-meal portion guide; no single meal is intended to meet your entire daily calorie target.";
}
