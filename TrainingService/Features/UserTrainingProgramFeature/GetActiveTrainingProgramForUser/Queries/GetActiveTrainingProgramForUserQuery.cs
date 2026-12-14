using MediatR;
using TrainingService.Features.Shared;
using TrainingService.Features.TrainingProgramFeature.GetActiveTrainingProgramForUser.Dtos;

namespace TrainingService.Features.UserTrainingProgramFeature.GetActiveTrainingProgramForUser.Queries
{
    public record GetActiveTrainingProgramForUserQuery(Guid UserId) : IRequest<RequestResponse<ActiveTrainingProgramInfoDto?>>;
}
