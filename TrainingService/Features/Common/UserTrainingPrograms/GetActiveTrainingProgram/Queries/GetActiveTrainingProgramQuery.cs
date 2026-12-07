using MediatR;
using TrainingService.Features.Common.UserTrainingPrograms.GetActiveTrainingProgram.Dtos;
using TrainingService.Features.Shared;

namespace TrainingService.Features.Common.UserTrainingPrograms.GetActiveTrainingProgram.Queries
{
    public record GetActiveTrainingProgramQuery(Guid UserId): IRequest<RequestResponse<ActiveAttemptDto>>;
}
