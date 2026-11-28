using FitnessProfileService.Domain;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Infrastructure.Persistence;

public sealed class FitnessProfileDbContext(DbContextOptions<FitnessProfileDbContext> options) : DbContext(options)
{
    public DbSet<FitnessProfile> FitnessProfiles => Set<FitnessProfile>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        => modelBuilder.ApplyConfigurationsFromAssembly(typeof(FitnessProfileDbContext).Assembly);
}
