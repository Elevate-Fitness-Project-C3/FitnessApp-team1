using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.Shared;
using TrainingService.Features.TrainingProgramFeature.GetActiveTrainingProgramForUser.Dtos;

namespace TrainingService.Features.UserTrainingProgramFeature.GetActiveTrainingProgramForUser.Queries
{
    public class GetActiveTrainingProgramForUserQueryHandler:IRequestHandler<GetActiveTrainingProgramForUserQuery, RequestResponse<ActiveTrainingProgramInfoDto>>
    {
        private readonly IGenericRepository<Domain.Entities.UserTrainingProgram> _userProgramRepo;
        public GetActiveTrainingProgramForUserQueryHandler(IGenericRepository<Domain.Entities.UserTrainingProgram> userProgramRepo)
        {
            _userProgramRepo = userProgramRepo;
        }
        public async Task<RequestResponse<ActiveTrainingProgramInfoDto>> Handle(GetActiveTrainingProgramForUserQuery request, CancellationToken ct)
        {
            var activeAttempt =await _userProgramRepo.GetAll()
                .Where(ac => ac.UserId == request.UserId &&
                ac.Status == AttemptStatus.Active)
                .Select(ac => new ActiveTrainingProgramInfoDto
                {
                    Id = ac.Id,
                    TrainingProgramId = ac.TrainingProgramId,
                    ProgramTitle = ac.TrainingProgram.Title,
                    StartAt = ac.StartedAt
                }).FirstOrDefaultAsync(ct);

            if (activeAttempt == null)
                return RequestResponse<ActiveTrainingProgramInfoDto>.Fail("No active training program found.");
            
            return RequestResponse<ActiveTrainingProgramInfoDto>.Ok(activeAttempt);
        }
    }
}
