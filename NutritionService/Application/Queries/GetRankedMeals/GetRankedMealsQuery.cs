using MediatR;
using NutritionService.Application.DTOs;
using NutritionService.Domain.Enums;

namespace NutritionService.Application.Queries.GetRankedMeals;

public record GetRankedMealsQuery(
    MealType? Type,
    int Page,
    int PageSize,
    DailyCalorieTargetResponse Target
) : IRequest<MealRecommendationsResponse>;
