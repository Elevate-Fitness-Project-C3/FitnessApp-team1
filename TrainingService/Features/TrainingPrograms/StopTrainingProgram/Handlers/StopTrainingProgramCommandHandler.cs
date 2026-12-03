using MediatR;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.Common.UserTrainingPrograms.GetActiveTrainingProgram.Queries;
using TrainingService.Features.Common.WorkoutSessions.HasInProgressWorkoutSession.Queries;
using TrainingService.Features.Shared;
using TrainingService.Features.TrainingPrograms.StopTrainingProgram.Commands;

namespace TrainingService.Features.TrainingPrograms.StopTrainingProgram.Handlers
{
    public class StopTrainingProgramCommandHandler : IRequestHandler<StopTrainingProgramCommand, RequestResponse<Unit>>
    {
        private readonly IMediator _mediator;
        private readonly IGenericRepository<UserTrainingProgram> _userProgramRepo;
        private readonly IUnitOfWork _unitOfWork;
        public StopTrainingProgramCommandHandler(IMediator mediator, IGenericRepository<UserTrainingProgram> userProgramRepo, IUnitOfWork unitOfWork)
        {
            _mediator = mediator; 
            _userProgramRepo = userProgramRepo; 
            _unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse<Unit>> Handle(StopTrainingProgramCommand request, CancellationToken cancellationToken)
        {
            var activeResult = await _mediator.Send(new GetActiveTrainingProgramQuery(request.UserId), cancellationToken);
            if (!activeResult.Success)
                return RequestResponse<Unit>.Fail("No active program to stop.", 404);

            var sessionResult = await _mediator.Send(new HasInProgressWorkoutSessionQuery(request.UserId), cancellationToken);
            if (sessionResult.Data)
                return RequestResponse<Unit>.Fail("You have an in-progress workout session. Please finish or cancel it first.", 409);

            var stopped = new UserTrainingProgram
            {
                Id = activeResult.Data!.Id,        
                Status = AttemptStatus.Stopped,
                StoppedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _userProgramRepo.SaveInclude(stopped,
                nameof(UserTrainingProgram.Status),
                nameof(UserTrainingProgram.StoppedAt),
                nameof(UserTrainingProgram.UpdatedAt));
          

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return RequestResponse<Unit>.Ok(Unit.Value, "Program stopped successfully.");
        }
    }
}
