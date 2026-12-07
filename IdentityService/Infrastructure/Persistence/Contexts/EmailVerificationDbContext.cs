using IdentityService.Domain;
using IdentityService.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.Infrastructure.Persistence.Contexts;


public class EmailVerificationDbContext(DbContextOptions<EmailVerificationDbContext> options) : DbContext(options)
{
    public DbSet<EmailVerificationChallenge> Challenges => Set<EmailVerificationChallenge>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfiguration(new EmailVerificationChallengeConfiguration());
}
