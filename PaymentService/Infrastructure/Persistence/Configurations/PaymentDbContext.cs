using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.Entities;
namespace PaymentService.Infrastructure.Persistence.Configurations
{
    public class PaymentDbContext : DbContext
    {
        public PaymentDbContext(DbContextOptions<PaymentDbContext> options) : base(options) { }
       
        public DbSet<SubscriptionPlan> SubscriptionPlans => Set<SubscriptionPlan>();
        public DbSet<UserSubscription> UserSubscriptions => Set<UserSubscription>();
        public DbSet<PaymentTransaction> PaymentTransactions => Set<PaymentTransaction>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var configurations = new PaymentConfigurations();
            modelBuilder.ApplyConfiguration<SubscriptionPlan>(configurations);
            modelBuilder.ApplyConfiguration<UserSubscription>(configurations);
            modelBuilder.ApplyConfiguration<PaymentTransaction>(configurations);
        }
    }
}
