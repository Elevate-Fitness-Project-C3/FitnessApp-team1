using ProgressService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using ProgressService.Infrastrucure.Persistence.Configurations;

namespace ProgressService.Infrastrucure.Persistence.Seeding
{
    public class AchievementSeeder
    {
        private readonly ProgressDbContext _context;

        public AchievementSeeder(ProgressDbContext context) => _context = context;

        private static readonly Achievement[] Catalog =
        [
        new() { Id = Guid.Parse("a0000000-0000-0000-0000-000000000001"), Name = "First Workout",   Description = "Complete your first workout.",      RuleCode = "FIRST_WORKOUT" },
        new() { Id = Guid.Parse("a0000000-0000-0000-0000-000000000002"), Name = "Getting Started", Description = "Complete 5 workouts.",            RuleCode = "GETTING_STARTED" },
        new() { Id = Guid.Parse("a0000000-0000-0000-0000-000000000003"), Name = "Consistency",     Description = "Complete 10 workouts.",           RuleCode = "CONSISTENCY" },
        new() { Id = Guid.Parse("a0000000-0000-0000-0000-000000000004"), Name = "Weekly Warrior",  Description = "Stay active 4 weeks in a row.",   RuleCode = "WEEKLY_WARRIOR" },
    ];

        public async Task SeedAsync(CancellationToken ct = default)
        {
            var existing = await _context.Set<Achievement>()
                .Select(a => a.RuleCode)
                .ToListAsync(ct);

            var missing = Catalog.Where(a => !existing.Contains(a.RuleCode)).ToList();
            if (missing.Count == 0) return;

            _context.Set<Achievement>().AddRange(missing);
            await _context.SaveChangesAsync(ct);
        }
    }
}