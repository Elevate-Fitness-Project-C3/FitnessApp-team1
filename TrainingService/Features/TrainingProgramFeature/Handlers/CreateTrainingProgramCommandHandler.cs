using MediatR;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Domain.IRepositories;
using TrainingService.Features.Shared;
using TrainingService.Features.TrainingProgramFeature.Commands;
using TrainingService.Features.TrainingProgramFeature.Queries;

namespace TrainingService.Features.TrainingProgramFeature.Handlers
{
    public class CreateTrainingProgramCommandHandler : IRequestHandler<CreateTrainingProgramCommand, RequestResponse<Guid>>
    {
        private readonly IGenericRepository<TrainingProgram> _trainingProgramRepo;
        private readonly IMediator _mediator;
        public CreateTrainingProgramCommandHandler(IGenericRepository<TrainingProgram> trainingProgramRepo, IMediator mediator)
        {
            _trainingProgramRepo = trainingProgramRepo;
            _mediator = mediator;
        }
        public async Task<RequestResponse<Guid>> Handle(CreateTrainingProgramCommand request, CancellationToken ct)
        {
            if(string.IsNullOrWhiteSpace(request.Title))
                return RequestResponse<Guid>.Fail("Training program title is required.", 400);
            var title = request.Title.Trim();

            var existingProgram = await _mediator.Send(new IsTrainingProgramTitleTakenQuery(request.Title), ct);
            if(!existingProgram.Data)
                return RequestResponse<Guid>.Fail("Training program title is already taken.", 409);

            if (title.Length> 100)
                return RequestResponse<Guid>.Fail("Training program title cannot exceed 100 characters.", 400);

            var isTitleTaken = await _trainingProgramRepo.ExistsAsync(tp => tp.Title == request.Title, ct);
            if (isTitleTaken)
                return RequestResponse<Guid>.Fail("Training program title is already taken.", 409);

            if (request.Description?.Length > 500)
                return RequestResponse<Guid>.Fail(
                    "Training program description cannot exceed 500 characters.",
                    400);

            if (!Enum.IsDefined(request.FitnessGoal))
                return RequestResponse<Guid>.Fail("Invalid fitness goal.", 400);

            if (!Enum.IsDefined(request.ExperienceLevel))
                return RequestResponse<Guid>.Fail("Invalid experience level.", 400);

            if (!Enum.IsDefined(request.AccessTier))
                return RequestResponse<Guid>.Fail("Invalid access tier.", 400);

            if (request.DaysPerWeek < 1 || request.DaysPerWeek > 7)
                return RequestResponse<Guid>.Fail("Days per week must be between 1 and 7.", 400);
            if (request.DurationWeeks < 1)
                return RequestResponse<Guid>.Fail("Duration in weeks must be at least 1.", 400);

            var trainingProgram = new TrainingProgram
            {
                Title = title,
                Description = request.Description,
                Goal = request.FitnessGoal,
                RequiredLevel = request.ExperienceLevel,
                DurationWeeks = request.DurationWeeks,
                DaysPerWeek = request.DaysPerWeek,
                AccessTier = request.AccessTier,
                Status = ProgramStatus.Draft 
            };
            _trainingProgramRepo.Add(trainingProgram);
            await _trainingProgramRepo.SaveChangesAsync(ct);

            return RequestResponse<Guid>.Created(trainingProgram.Id, "Training program created successfully.");
        }
    }
}
