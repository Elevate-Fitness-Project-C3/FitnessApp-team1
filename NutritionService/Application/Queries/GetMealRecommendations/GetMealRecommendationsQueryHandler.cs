using MediatR;
using Microsoft.EntityFrameworkCore;
using NutritionService.Application.Common.Interfaces;
using NutritionService.Application.DTOs;
using NutritionService.Application.Queries.GetDailyCalorieTarget;
using NutritionService.Domain.Entities;
using NutritionService.Domain.Enums;

namespace NutritionService.Application.Queries.GetMealRecommendations;

public class GetMealRecommendationsQueryHandler : IRequestHandler<GetMealRecommendationsQuery, MealRecommendationsResponse>
{
    private readonly IGenericRepository<Meal> _mealRepository;
    private readonly ISender _sender;

    public GetMealRecommendationsQueryHandler(
        IGenericRepository<Meal> mealRepository,
        ISender sender)
    {
        _mealRepository = mealRepository;
        _sender = sender;
    }

    public async Task<MealRecommendationsResponse> Handle(GetMealRecommendationsQuery request, CancellationToken cancellationToken)
    {
        var target = await _sender.Send(new GetDailyCalorieTargetQuery(), cancellationToken);

        var query = _mealRepository.GetTableNoTracking()
            .Where(m => m.IsActive);

        if (request.Type.HasValue)
        {
            query = query.Where(m => m.Type == request.Type.Value);
        }

        var candidates = await query
            .Select(m => new MealCandidate(m.Id, m.Name, m.Type, m.Calories, m.ProteinGrams))
            .ToListAsync(cancellationToken);

        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 50);

        if (target.IsAvailable && target.TargetCalories.HasValue)
        {
            var goal = target.Goal ?? NutritionGoal.Maintain;
            var dailyTarget = target.TargetCalories.Value;

            var ranked = RankPersonalized(candidates, dailyTarget, goal);
            var pagedItems = ranked
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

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
                TotalCount: ranked.Count
            );
        }

        var fallbackRanked = candidates
            .OrderBy(m => m.Type)
            .ThenBy(m => m.Calories)
            .ThenByDescending(m => m.ProteinGrams)
            .ThenBy(m => m.Name, StringComparer.Ordinal)
            .ThenBy(m => m.Id)
            .Select(m => new MealRecommendationDto(
                Id: m.Id,
                Name: m.Name,
                Type: m.Type,
                Calories: m.Calories,
                ProteinGrams: (decimal)m.ProteinGrams,
                SuitabilityLabel: "Catalog meal",
                Reason: "Active catalog meal sorted by meal type and calories (personalized target unavailable)."
            ))
            .ToList();

        var fallbackItems = fallbackRanked
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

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
            TotalCount: fallbackRanked.Count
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
                var reason =
                    $"{x.Meal.Calories} kcal and {x.Meal.ProteinGrams:0.#} g protein; aligned with {goal} per-{mealTypeLabel} portion reference (~{roundedShare} kcal, {sharePercent}% of {dailyTargetCalories} kcal/day target).";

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
            return "Higher calorie option";
        }

        if (calories < shareCalories * 0.75)
        {
            return "Lighter option";
        }

        return "Good fit";
    }

    private sealed record MealCandidate(
        Guid Id,
        string Name,
        MealType Type,
        int Calories,
        double ProteinGrams
    );
}
