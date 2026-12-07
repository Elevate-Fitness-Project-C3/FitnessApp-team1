using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.Shared;
using TrainingService.Features.WorkoutSessionFeature.Dtos;

namespace TrainingService.Features.WorkoutSessionFeature.ExsitActiveProgramForUser.Queries
{
    // I need to retrun the active program for a user if it exists, otherwise return null and retrun it in dto or just guid? in the response
    public class ExistingUserActiveProgramHandler:IRequestHandler<ExistingUserActiveProgram,RequestResponse<ActiveProgramDto>>
    {
        private readonly IGenericRepository<UserTrainingProgram> _programRepo;
        public ExistingUserActiveProgramHandler( IGenericRepository<UserTrainingProgram> programRepo)
        {
            _programRepo= programRepo;
        }
        public async Task<RequestResponse<ActiveProgramDto>> Handle(ExistingUserActiveProgram request, CancellationToken ct)
        {
            var activeProgram = await _programRepo.GetAll()
                .Where(p => p.UserId == request.UserId&&
                            p.Status == AttemptStatus.Active)
                .Select(p => new ActiveProgramDto
                {
                    UserTrainingProgramId = p.Id,
                    TrainingProgramId = p.TrainingProgramId
                })
                .FirstOrDefaultAsync(ct);
            
            if (activeProgram == null)
                return RequestResponse<ActiveProgramDto>.Fail(
                    "No active training program found for the user.");

            return RequestResponse<ActiveProgramDto>.Ok(activeProgram);
        }
    }
}
