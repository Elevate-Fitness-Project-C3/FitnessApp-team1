using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.Common.UserTrainingPrograms.GetActiveTrainingProgram.Dtos;
using TrainingService.Features.Common.UserTrainingPrograms.GetActiveTrainingProgram.Queries;
using TrainingService.Features.Shared;

namespace TrainingService.Features.Common.UserTrainingPrograms.GetActiveTrainingProgram.Handlers
{
    public class GetActiveTrainingProgramQueryHandler : IRequestHandler<GetActiveTrainingProgramQuery, RequestResponse<ActiveAttemptDto>>
    {
        private readonly IGenericRepository<UserTrainingProgram> _userProgramRepo;

        public GetActiveTrainingProgramQueryHandler(IGenericRepository<UserTrainingProgram> userProgramRepo)
        {
            _userProgramRepo = userProgramRepo;
        }

        public async Task<RequestResponse<ActiveAttemptDto>> Handle(GetActiveTrainingProgramQuery request, CancellationToken cancellationToken)
        {
            var attempt = await _userProgramRepo.GetAll()
                 .Where(up => up.UserId == request.UserId && up.Status == AttemptStatus.Active)
                 .Select(up => 
                  new ActiveAttemptDto(up.Id, up.TrainingProgramId))
                 .FirstOrDefaultAsync(cancellationToken);

            return attempt is null
                ? RequestResponse<ActiveAttemptDto>.Fail("No active program.", 404)
                : RequestResponse<ActiveAttemptDto>.Ok(attempt);
        }
    }
}
