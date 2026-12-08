using MediatR;
using TrainingService.Domain.Entities;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.ProgramWorkoutSlotFeature.Commands;
using TrainingService.Features.ProgramWorkoutSlotFeature.Queries;
using TrainingService.Features.Shared;

namespace TrainingService.Features.ProgramWorkoutSlotFeature.CreateProgramWorkoutSlot.Commands
{
    public class CreateProgramWorkoutSlotCommandHandler:IRequestHandler<CreateProgramWorkoutSlotCommand,RequestResponse<Guid>>
    {
        private readonly IGenericRepository<ProgramWorkoutSlot> _programWorkoutSlotRepo;
        private readonly IMediator _mediator;
        public CreateProgramWorkoutSlotCommandHandler(IGenericRepository<ProgramWorkoutSlot> programWorkoutSlotRepo, IMediator mediator)
        {
            _programWorkoutSlotRepo = programWorkoutSlotRepo;
            _mediator = mediator;
        }
        public async Task<RequestResponse<Guid>> Handle(CreateProgramWorkoutSlotCommand request, CancellationToken cancellationToken)
        {
            if(request.DayNumber < 1 || request.DayNumber > 7)
                return RequestResponse<Guid>.Fail("Day of week must be between 1 and 7.", 400);
           
            var slotExists= await _mediator.Send(new ProgramWorkoutSlotExistsQuery
            (
               request.ProgramId,
               request.WeekNumber,
               request.DayNumber
            ), cancellationToken);

            if (slotExists.Data)
                return RequestResponse<Guid>.Fail("A workout slot already exists for the specified program, week, and day.", 409);
            var programWorkoutSlot = new ProgramWorkoutSlot
            {
                ProgramId = request.ProgramId,
                WorkoutId = request.WorkoutId,
                DayNumber = request.DayNumber,
                WeekNumber = request.WeekNumber
            };
            _programWorkoutSlotRepo.Add(programWorkoutSlot);
            await _programWorkoutSlotRepo.SaveChangesAsync(cancellationToken);
            return RequestResponse<Guid>.Created(programWorkoutSlot.Id, "Program workout slot created successfully.");
        }
    
    }
}
