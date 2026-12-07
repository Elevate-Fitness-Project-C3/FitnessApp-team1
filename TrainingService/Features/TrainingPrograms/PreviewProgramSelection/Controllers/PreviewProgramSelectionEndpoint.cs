using FitnessApp.Auth;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TrainingService.Features.Shared;
using TrainingService.Features.TrainingPrograms.PreviewProgramSelection.Dtos;
using TrainingService.Features.TrainingPrograms.PreviewProgramSelection.Queries;

namespace TrainingService.Features.TrainingPrograms.PreviewProgramSelection.Controllers
{
    public static class PreviewProgramSelectionEndpoint
    {
          public static void MapPreviewProgramSelectionEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/api/training-programs/{id:guid}/preview-selection", async (
                [FromRoute] Guid id,
                ICurrentUser currentUser,
                IMediator mediator,
                CancellationToken ct) =>
            {
                var result = await mediator.Send(new PreviewProgramSelectionQuery(id, currentUser.UserId), ct);
                var response = EndpointResponse<ProgramSelectionPreviewDto>.FromResult(result);
                return Results.Json(response, statusCode: response.StatusCode);
            })
            .WithTags("TrainingPrograms")
            .WithName("PreviewProgramSelection")
            .RequireAuthorization();
        }
    
    }
}
