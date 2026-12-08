using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.Common.UserTrainingPrograms.GetActiveTrainingProgram.Queries;
using TrainingService.Features.Shared;
using TrainingService.Features.TrainingPrograms.SwitchTrainingProgram.Commands;

namespace TrainingService.Features.TrainingPrograms.SwitchTrainingProgram.Handlers
{
    public class StopActiveTrainingProgramCommandHandler: IRequestHandler<StopActiveTrainingProgramCommand, RequestResponse<Unit>>
    {
        private readonly IGenericRepository<UserTrainingProgram> _userProgramRepo;
        private readonly IMediator _mediator;

        public StopActiveTrainingProgramCommandHandler(
            IGenericRepository<UserTrainingProgram> userProgramRepo,
            IMediator mediator)
        {
            _userProgramRepo = userProgramRepo;
            _mediator = mediator;
        }

        public async Task<RequestResponse<Unit>> Handle(StopActiveTrainingProgramCommand request, CancellationToken cancellationToken)
        {
            var stopped = new UserTrainingProgram
            {
                Id = request.AttemptId,
                Status = AttemptStatus.Stopped,
                StoppedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

             _userProgramRepo.SaveInclude(stopped,
                nameof(UserTrainingProgram.Status),
                nameof(UserTrainingProgram.StoppedAt),
                nameof(UserTrainingProgram.UpdatedAt));

            return RequestResponse<Unit>.Ok(Unit.Value, "Active program stopped.");
        }
    }
}
