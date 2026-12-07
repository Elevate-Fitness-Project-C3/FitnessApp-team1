using MediatR;
using NutritionService.Application.DTOs;
using NutritionService.Application.Queries.GetDailyCalorieTarget;
using NutritionService.Application.Queries.GetRankedMeals;

namespace NutritionService.Application.Orchestrators.GetMealRecommendations;

public class GetMealRecommendationsOrchestratorHandler
    : IRequestHandler<GetMealRecommendationsOrchestratorRequest, MealRecommendationsResponse>
{
    private readonly ISender _sender;

    public GetMealRecommendationsOrchestratorHandler(ISender sender)
    {
        _sender = sender;
    }

    public async Task<MealRecommendationsResponse> Handle(
        GetMealRecommendationsOrchestratorRequest request,
        CancellationToken cancellationToken)
    {
        var target = await _sender.Send(new GetDailyCalorieTargetQuery(), cancellationToken);
        return await _sender.Send(
            new GetRankedMealsQuery(request.Type, request.Page, request.PageSize, target),
            cancellationToken);
    }
}
