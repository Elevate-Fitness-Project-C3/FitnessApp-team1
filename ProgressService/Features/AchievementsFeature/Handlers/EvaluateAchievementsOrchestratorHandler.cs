using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ProgressService.Domain.IRepositories;
using ProgressService.Features.AchievementsFeature.Commands;
using ProgressService.Features.AchievementsFeature.Helpers;
using ProgressService.Features.AchievementsFeature.Orchestrators;
using ProgressService.Features.AchievementsFeature.Queries;
using ProgressService.Features.WeeklyStreakFeature.Calculators;
using ProgressService.Shared;

namespace ProgressService.Features.AchievementsFeature.Handlers
{
    public class EvaluateAchievementsOrchestratorHandler : IRequestHandler<EvaluateAchievementsOrchestrator, RequestResponse<int>>
    {
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;

        public EvaluateAchievementsOrchestratorHandler(IMediator mediator, IUnitOfWork unitOfWork)
        {
            _mediator = mediator;
            _unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse<int>> Handle(EvaluateAchievementsOrchestrator request, CancellationToken cancellationToken)
        {
            //1. Get the timestamps of the user's workouts:
            var timestamps = await _mediator.Send(new GetWorkoutTimestampsQuery(request.UserId), cancellationToken);
            if(!timestamps.Success)
                return RequestResponse<int>.Fail(timestamps.Message, timestamps.StatusCode);

            //2. Get the earned achievement ids for the user:
            var earnedAchievementIds = await _mediator.Send(new GetEarnedAchievementIdsQuery(request.UserId), cancellationToken);
            if (!earnedAchievementIds.Success)
                return RequestResponse<int>.Fail(earnedAchievementIds.Message, earnedAchievementIds.StatusCode);

            //3. Get the achievement catalog:
            var catalog = await _mediator.Send(new GetAchievementCatalogQuery(), cancellationToken);
            if (!catalog.Success)
                return RequestResponse<int>.Fail(catalog.Message, catalog.StatusCode);

            //4. Calculate the total number of workouts and the longest streak:
            var total = timestamps.Data!.Count;
            var now = DateTime.UtcNow;
            var (_, longestStreak) = WeeklyStreakCalculator.Calculate(timestamps.Data!, now, CairoTime.Zone);
            var alreadyEarned = earnedAchievementIds.Data!.ToHashSet();

            //5. Determine which achievements to award:
            var toAward = catalog.Data!
                .Where(a=> !alreadyEarned.Contains(a.Id)) 
                .Where(a => AchievementRules.IsSatisfied(a.RuleCode, total, longestStreak))
                .ToList();

            if(toAward.Count == 0)
                return RequestResponse<int>.Ok(0);

            //6. Award the achievements in a transaction:
            try
            {
                await _unitOfWork.ExecuteAsync(async () =>
                {
                    foreach (var achievement in toAward)
                        await _mediator.Send(new AwardAchievementCommand(request.UserId, achievement.Id, now), cancellationToken);
                }, cancellationToken);

                return RequestResponse<int>.Ok(toAward.Count);
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                // Someone granted it between our check and our save: a race, not a failure (AC03)
                return RequestResponse<int>.Ok(0);
            }

        }
    }
}
