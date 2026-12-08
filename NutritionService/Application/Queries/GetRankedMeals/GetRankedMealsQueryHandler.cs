using MediatR;
using Microsoft.EntityFrameworkCore;
using NutritionService.Application.Common.Interfaces;
using NutritionService.Application.DTOs;
using NutritionService.Domain.Entities;
using NutritionService.Domain.Enums;

namespace NutritionService.Application.Queries.GetRankedMeals;

public class GetRankedMealsQueryHandler : IRequestHandler<GetRankedMealsQuery, MealRecommendationsResponse>
{
    private const string GoodFitLabel = "Good fit";
    private const string HigherCalorieLabel = "Higher calorie option";
    private const string LighterOptionLabel = "Lighter option";

    private readonly IGenericRepository<Meal> _mealRepository;

    public GetRankedMealsQueryHandler(IGenericRepository<Meal> mealRepository)
    {
        _mealRepository = mealRepository;
    }

    public async Task<MealRecommendationsResponse> Handle(GetRankedMealsQuery request, CancellationToken cancellationToken)
    {
        var baseQuery = _mealRepository.GetTableNoTracking()
            .Where(m => m.IsActive);

        if (request.Type.HasValue)
        {
            baseQuery = baseQuery.Where(m => m.Type == request.Type.Value);
        }

        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 50);
        long offset = (long)(page - 1) * pageSize;

        var target = request.Target;

        if (!target.IsAvailable || !target.TargetCalories.HasValue)
        {
            var totalCount = await baseQuery.CountAsync(cancellationToken);

            List<MealRecommendationDto> fallbackItems = offset >= totalCount
                ? []
                : await baseQuery
                    .OrderBy(m => m.Type)
                    .ThenBy(m => m.Calories)
                    .ThenByDescending(m => m.ProteinGrams)
                    .ThenBy(m => m.Name)
                    .ThenBy(m => m.Id)
                    .Skip((int)offset)
                    .Take(pageSize)
                    .Select(m => new MealRecommendationDto(
                        m.Id,
                        m.Name,
                        m.Type,
                        m.Calories,
                        (decimal)m.ProteinGrams,
                        "Catalog meal",
                        "Active catalog meal sorted by meal type and calories (personalized target unavailable)."))
                    .ToListAsync(cancellationToken);

            var fallbackMessage = string.IsNullOrWhiteSpace(target.Message)
                ? "Personalized calorie target is unavailable; showing active catalog meals."
                : target.Message;

            return new MealRecommendationsResponse(
                IsPersonalized: false,
                Goal: target.Goal,
                DailyTargetCalories: null,
                Units: MealRecommendationsResponse.DefaultUnits,
                Status: MealRecommendationsResponse.CatalogFallbackStatus,
                Message: fallbackMessage,
                PortionGuidance: MealRecommendationsResponse.DefaultPortionGuidance,
                Disclaimer: DailyCalorieTargetResponse.GeneralEstimateDisclaimer,
                Items: fallbackItems,
                Page: page,
                PageSize: pageSize,
                TotalCount: totalCount
            );
        }

        var candidates = await baseQuery
            .Select(m => new MealCandidate(m.Id, m.Name, m.Type, m.Calories, m.ProteinGrams))
            .ToListAsync(cancellationToken);

        var goal = target.Goal ?? NutritionGoal.Maintain;
        var dailyTarget = target.TargetCalories.Value;

        var ranked = RankPersonalized(candidates, dailyTarget, goal);
        var personalizedTotalCount = ranked.Count;
        var pagedItems = offset >= personalizedTotalCount
            ? []
            : ranked.Skip((int)offset).Take(pageSize).ToList();

        var message = string.IsNullOrWhiteSpace(target.Message)
            ? $"Personalized meal suggestions ranked for your {goal} goal ({dailyTarget} kcal/day target)."
            : target.Message;

        return new MealRecommendationsResponse(
            IsPersonalized: true,
            Goal: goal,
            DailyTargetCalories: dailyTarget,
            Units: MealRecommendationsResponse.DefaultUnits,
            Status: MealRecommendationsResponse.PersonalizedStatus,
            Message: message,
            PortionGuidance: MealRecommendationsResponse.DefaultPortionGuidance,
            Disclaimer: DailyCalorieTargetResponse.GeneralEstimateDisclaimer,
            Items: pagedItems,
            Page: page,
            PageSize: pageSize,
            TotalCount: personalizedTotalCount
        );
    }

    private static List<MealRecommendationDto> RankPersonalized(
        List<MealCandidate> candidates,
        int dailyTargetCalories,
        NutritionGoal goal)
    {
        var scored = candidates.Select(m =>
        {
            var shareRatio = GetMealShareRatio(m.Type);
            var shareCalories = dailyTargetCalories * shareRatio;
            var distance = Math.Abs(m.Calories - shareCalories);
            return (Meal: m, ShareRatio: shareRatio, ShareCalories: shareCalories, Distance: distance);
        });

        var ordered = goal switch
        {
            NutritionGoal.GradualLoss => scored
                .OrderBy(x => x.Distance)
                .ThenBy(x => x.Meal.Calories)
                .ThenByDescending(x => x.Meal.ProteinGrams)
                .ThenBy(x => x.Meal.Type)
                .ThenBy(x => x.Meal.Name, StringComparer.Ordinal)
                .ThenBy(x => x.Meal.Id),

            NutritionGoal.GradualGain => scored
                .OrderBy(x => x.Distance)
                .ThenByDescending(x => x.Meal.ProteinGrams)
                .ThenByDescending(x => x.Meal.Calories)
                .ThenBy(x => x.Meal.Type)
                .ThenBy(x => x.Meal.Name, StringComparer.Ordinal)
                .ThenBy(x => x.Meal.Id),

            _ => scored
                .OrderBy(x => x.Distance)
                .ThenByDescending(x => x.Meal.ProteinGrams)
                .ThenBy(x => x.Meal.Type)
                .ThenBy(x => x.Meal.Name, StringComparer.Ordinal)
                .ThenBy(x => x.Meal.Id)
        };

        return ordered
            .Select(x =>
            {
                var suitability = GetSuitabilityLabel(x.Meal.Calories, x.ShareCalories);
                var sharePercent = (int)Math.Round(x.ShareRatio * 100);
                var roundedShare = (int)Math.Round(x.ShareCalories);
                var mealTypeLabel = x.Meal.Type.ToString().ToLowerInvariant();
                var comparisonClause = suitability switch
                {
                    HigherCalorieLabel => $"higher calorie option compared with your {goal} per-{mealTypeLabel} portion reference",
                    LighterOptionLabel => $"lighter option compared with your {goal} per-{mealTypeLabel} portion reference",
                    _ => $"aligned with {goal} per-{mealTypeLabel} portion reference"
                };
                var reason =
                    $"{x.Meal.Calories} kcal and {x.Meal.ProteinGrams:0.#} g protein; {comparisonClause} (~{roundedShare} kcal, {sharePercent}% of {dailyTargetCalories} kcal/day target).";

                return new MealRecommendationDto(
                    Id: x.Meal.Id,
                    Name: x.Meal.Name,
                    Type: x.Meal.Type,
                    Calories: x.Meal.Calories,
                    ProteinGrams: (decimal)x.Meal.ProteinGrams,
                    SuitabilityLabel: suitability,
                    Reason: reason
                );
            })
            .ToList();
    }

    private static double GetMealShareRatio(MealType mealType) => mealType switch
    {
        MealType.Breakfast => 0.25,
        MealType.Lunch => 0.35,
        MealType.Dinner => 0.30,
        MealType.Snack => 0.10,
        _ => 0.25
    };

    private static string GetSuitabilityLabel(int calories, double shareCalories)
    {
        if (calories > shareCalories * 1.15)
        {
            return HigherCalorieLabel;
        }

        if (calories < shareCalories * 0.75)
        {
            return LighterOptionLabel;
        }

        return GoodFitLabel;
    }

    private sealed record MealCandidate(
        Guid Id,
        string Name,
        MealType Type,
        int Calories,
        double ProteinGrams
    );
}
