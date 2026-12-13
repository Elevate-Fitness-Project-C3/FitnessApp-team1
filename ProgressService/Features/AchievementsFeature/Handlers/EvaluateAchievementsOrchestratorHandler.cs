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
using System.Timers;

namespace ProgressService.Features.AchievementsFeature.Handlers
{
    public class EvaluateAchievementsOrchestratorHandler : IRequestHandler<EvaluateAchievementsOrchestrator, RequestResponse<int>>
    {
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _time;
        public EvaluateAchievementsOrchestratorHandler(IMediator mediator, IUnitOfWork unitOfWork ,TimeProvider time)
        {
            _mediator = mediator;
            _unitOfWork = unitOfWork;
            _time = time;
        }
        public async Task<RequestResponse<int>> Handle(EvaluateAchievementsOrchestrator request, CancellationToken cancellationToken)
        {
            //1. Read the facts that don't change between attempts
            var timestamps = await _mediator.Send(new GetWorkoutTimestampsQuery(request.UserId), cancellationToken);
            if (!timestamps.Success)
                return RequestResponse<int>.Fail(timestamps.Message, timestamps.StatusCode);

            //2. Read the achievement catalog that doesn't change between attempts
            var catalog = await _mediator.Send(new GetAchievementCatalogQuery(), cancellationToken);
            if (!catalog.Success)
                return RequestResponse<int>.Fail(catalog.Message, catalog.StatusCode);

            //3. Calculate the facts that don't change between attempts
            var now = _time.GetUtcNow().UtcDateTime;
            var total = timestamps.Data!.Count;
            var (_, longestStreak) = WeeklyStreakCalculator.Calculate(timestamps.Data!, now, CairoTime.Zone);

            //4. Attempt to award achievements, retrying if there are conflicts
            const int maxAttempts = 3;
            for (var attempt = 1; attempt <= maxAttempts; attempt++)
            {
                // Re-read what is already earned on EVERY attempt
                var earned = await _mediator.Send(new GetEarnedAchievementIdsQuery(request.UserId), cancellationToken);
                if (!earned.Success)
                    return RequestResponse<int>.Fail(earned.Message, earned.StatusCode);

                var alreadyEarned = earned.Data!.ToHashSet();

                var toAward = catalog.Data!
                    .Where(a => !alreadyEarned.Contains(a.Id))
                    .Where(a => AchievementRules.IsSatisfied(a.RuleCode, total, longestStreak))
                    .ToList();

                if (toAward.Count == 0)
                    return RequestResponse<int>.Ok(0);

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
                    // Someone else awarded one of them. The transaction was rolled back, so loop:
                    // re-read what is earned now and award only what is still missing.
                }
            }

            // Still conflicting after retries: let MassTransit retry the message
            throw new InvalidOperationException("Achievement evaluation kept conflicting; retry later.");
        }
    }
}
