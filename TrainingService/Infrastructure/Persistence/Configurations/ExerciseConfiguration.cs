namespace TrainingService.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrainingService.Domain.Entities;

public class ExerciseConfiguration : IEntityTypeConfiguration<Exercise>
{
    public void Configure(EntityTypeBuilder<Exercise> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(150)
            .UseCollation("Latin1_General_100_CI_AS");
        builder.Property(x => x.Description).IsRequired().HasMaxLength(2000);
        builder.HasIndex(x => x.Name).IsUnique()
            .HasFilter("[IsDeleted] = 0")
            .HasDatabaseName("UX_Exercises_Name_NotDeleted");
    }
}
