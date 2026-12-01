using MediatR;
using NutritionService.Application.DTOs;
using NutritionService.Domain.Enums;

namespace NutritionService.Application.Queries.GetMealRecommendations;

public record GetMealRecommendationsQuery(
    MealType? Type = null,
    int Page = 1,
    int PageSize = 10
) : IRequest<MealRecommendationsResponse>;
