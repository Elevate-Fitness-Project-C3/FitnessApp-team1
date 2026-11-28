using FitnessProfileService.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitnessProfileService.Infrastructure.Persistence.Configurations;

public sealed class FitnessProfileConfiguration : IEntityTypeConfiguration<FitnessProfile>
{
    public void Configure(EntityTypeBuilder<FitnessProfile> builder)
    {
        builder.ToTable("FitnessProfiles", table => table.HasCheckConstraint(
            "CK_FitnessProfiles_AvailableDaysPerWeek",
            "AvailableDaysPerWeek BETWEEN 1 AND 7"));

        builder.HasKey(profile => profile.Id);
        builder.Property(profile => profile.Id).ValueGeneratedNever();

        builder.HasIndex(profile => profile.UserId)
            .IsUnique()
            .HasDatabaseName("IX_FitnessProfiles_UserId");

        builder.Property(profile => profile.UserId).IsRequired();
        builder.Property(profile => profile.TrainingExperienceLevel)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();
        builder.Property(profile => profile.PhysicalActivityLevel)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();
        builder.Property(profile => profile.AvailableDaysPerWeek).IsRequired();

        builder.Property(profile => profile.CreatedAt).IsRequired();
    }
}
