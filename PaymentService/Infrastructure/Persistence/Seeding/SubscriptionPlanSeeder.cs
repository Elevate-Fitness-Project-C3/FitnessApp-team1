using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Enums;
using PaymentService.Infrastructure.Persistence.Configurations;

namespace PaymentService.Infrastructure.Persistence.Seeding
{
    public class SubscriptionPlanSeeder
    {
        private readonly PaymentDbContext _context;

        public SubscriptionPlanSeeder(PaymentDbContext context) => _context = context;

        private static readonly SubscriptionPlan[] Catalog =
        [
            new() { Id = Guid.Parse("b0000000-0000-0000-0000-000000000001"), Name = "Free",            Tier = AccessTier.Free,    Price = 0m,   DurationMonths = 0,  IsActive = true },
            new() { Id = Guid.Parse("b0000000-0000-0000-0000-000000000002"), Name = "Premium Monthly", Tier = AccessTier.Premium, Price = 9.99m, DurationMonths = 1,  IsActive = true },
            new() { Id = Guid.Parse("b0000000-0000-0000-0000-000000000003"), Name = "Premium Yearly",  Tier = AccessTier.Premium, Price = 99m,  DurationMonths = 12, IsActive = true },
        ];

        public async Task SeedAsync(CancellationToken ct = default)
        {
            var existing = await _context.SubscriptionPlans
                .AsNoTracking()
                .Select(p => p.Name)
                .ToListAsync(ct);

            var missing = Catalog.Where(p => !existing.Contains(p.Name)).ToList();
            if (missing.Count == 0) return;

            _context.SubscriptionPlans.AddRange(missing);
            await _context.SaveChangesAsync(ct);
        }
    }
}
