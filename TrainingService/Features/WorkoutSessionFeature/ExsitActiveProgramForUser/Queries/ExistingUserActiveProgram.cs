using MediatR;
using TrainingService.Features.Shared;
using TrainingService.Features.WorkoutSessionFeature.Dtos;

namespace TrainingService.Features.WorkoutSessionFeature.ExsitActiveProgramForUser.Queries
{
    public record ExistingUserActiveProgram(Guid UserId) : IRequest<RequestResponse<ActiveProgramDto>>;
}
