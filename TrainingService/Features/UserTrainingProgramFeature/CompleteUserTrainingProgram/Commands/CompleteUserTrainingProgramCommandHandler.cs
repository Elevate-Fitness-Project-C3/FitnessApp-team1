using MediatR;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.Shared;
using Microsoft.EntityFrameworkCore;

namespace TrainingService.Features.UserTrainingProgramFeature.CompleteUserTrainingProgram.Commands
{
    public class CompleteUserTrainingProgramCommandHandler : IRequestHandler<CompleteUserTrainingProgramCommand, RequestResponse<Guid>>
    {
        private readonly IGenericRepository<UserTrainingProgram> _userProgramRepo;

        public CompleteUserTrainingProgramCommandHandler(
            IGenericRepository<UserTrainingProgram> userProgramRepo)
        {
            _userProgramRepo = userProgramRepo;
        }

        public async Task<RequestResponse<Guid>> Handle(
            CompleteUserTrainingProgramCommand request,
            CancellationToken ct)
        {
            var attempt = await _userProgramRepo.GetAll()
                .FirstOrDefaultAsync(
                    p => p.Id == request.AttemptId && p.UserId == request.UserId,
                    ct);

            if (attempt == null)
                return RequestResponse<Guid>.Fail(
                    "User training program attempt not found.", 404);

            if (attempt.Status == AttemptStatus.Completed)
                return RequestResponse<Guid>.Ok(
                    attempt.Id, "Training program is already completed.");

            if (attempt.Status != AttemptStatus.Active)
                return RequestResponse<Guid>.Fail(
                    "Only an active training program can be completed.");

            var completedAt = DateTime.UtcNow;
            attempt.Status = AttemptStatus.Completed;
            attempt.CompletedAt = completedAt;
            attempt.UpdatedAt = completedAt;

            _userProgramRepo.SaveInclude(
                attempt,
                nameof(UserTrainingProgram.Status),
                nameof(UserTrainingProgram.CompletedAt),
                nameof(UserTrainingProgram.UpdatedAt));

            await _userProgramRepo.SaveChangesAsync(ct);

            return RequestResponse<Guid>.Ok(
                attempt.Id, "Training program completed successfully.");
        }
    }
}

