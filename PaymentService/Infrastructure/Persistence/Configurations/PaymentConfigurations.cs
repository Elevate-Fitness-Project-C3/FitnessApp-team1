using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PaymentService.Domain.Entities;

namespace PaymentService.Infrastructure.Persistence.Configurations
{
    public class PaymentConfigurations : IEntityTypeConfiguration<SubscriptionPlan>,
        IEntityTypeConfiguration<PaymentTransaction>,
        IEntityTypeConfiguration<UserSubscription>

    {
        #region SubscriptionPlan  (PAY-01) :
        public void Configure(EntityTypeBuilder<SubscriptionPlan> b)
        {
            b.ToTable("SubscriptionPlans", t =>
            {
                t.HasCheckConstraint("CK_SubscriptionPlans_Price", "[Price] >= 0");
                t.HasCheckConstraint("CK_SubscriptionPlans_Duration", "[DurationMonths] >= 0");
            });

            b.HasKey(x => x.Id);

            b.Property(x => x.Name).IsRequired().HasMaxLength(100);
            b.Property(x => x.Price).HasPrecision(18, 2);

            // PAY-01 AC01: the catalogue query shows active plans only
            b.HasIndex(x => new { x.IsActive, x.Tier });
            b.HasIndex(x => x.Name).IsUnique();
        }
        #endregion

        #region UserSubscription  (PAY-02)
        public void Configure(EntityTypeBuilder<UserSubscription> builder)
        {
            builder.ToTable("UserSubscriptions");
            builder.HasKey(x => x.Id);

            // SubscriptionPlan (1) <- UserSubscription (N) :
            builder.HasOne(x => x.Plan)
                .WithMany(p => p.UserSubscriptions)
                .HasForeignKey(x => x.PlanId)
                .OnDelete(DeleteBehavior.Restrict);

            // "does this user have an active subscription?" runs on every premium check
            builder.HasIndex(x => new { x.UserId, x.Status });

            // One Active subscription per user, enforced by the database (Status = 0 is Active)
            builder.HasIndex(x => x.UserId)
             .IsUnique()
             .HasFilter("[Status] = 0")
             .HasDatabaseName("UX_UserSubscriptions_UserId_Active");

            // Optimistic concurrency: a stale UPDATE (another request changed the row) fails instead of overwriting
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
        #endregion


        #region PaymentTransaction  (PAY-02)
        public void Configure(EntityTypeBuilder<PaymentTransaction> b)
        {
            b.ToTable("PaymentTransactions", t =>
                t.HasCheckConstraint("CK_PaymentTransactions_Amount", "[Amount] >= 0"));

            b.HasKey(x => x.Id);

            b.Property(x => x.Amount).HasPrecision(18, 2);
            b.Property(x => x.IdempotencyKey).IsRequired().HasMaxLength(100);

            // PAY-02: the same request never produces a second successful charge (enforced by the DB)
            b.HasIndex(x => x.IdempotencyKey).IsUnique();

            // SubscriptionPlan (1) <- PaymentTransaction (N)
            b.HasOne(x => x.Plan)
             .WithMany(p => p.PaymentTransactions)
             .HasForeignKey(x => x.PlanId)
             .OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(x => x.UserId);
        }
        #endregion


    }
}
