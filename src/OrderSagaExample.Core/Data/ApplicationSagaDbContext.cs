using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using OrderSagaExample.Core.Sagas;
using MassTransit.En.EntityFrameworkCoreIntegration;

namespace OrderSagaExample.Infrastructure.Data;

public class ApplicationSagaDbContext : DbContext
{
    public DbSet<OrderState> OrderStates { get; set; } = null!;
    public DbSet<OfferState> OfferStates { get; set; } = null!;
    public DbSet<UserRegistrationState> UserRegistrationStates { get; set; } = null!;

    public ApplicationSagaDbContext() { }
    
    public ApplicationSagaDbContext(DbContextOptions<ApplicationSagaDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Define o schema padrão para todas as tabelas
        modelBuilder.HasDefaultSchema("saga");

        modelBuilder.Entity<OrderState>(entity =>
        {
            entity.ToTable("OrderStates");
            entity.HasKey(e => e.CorrelationId);
            entity.Property(e => e.ProductIds)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList(),
                    new ValueComparer<List<int>>(
                        (c1, c2) => c1 == null && c2 == null || c1 != null && c2 != null && c1.SequenceEqual(c2),
                        c => c == null ? 0 : c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                        c => c == null ? new List<int>() : c.ToList())
                );
            entity.Property(e => e.CurrentState).HasMaxLength(100);
            entity.Property(e => e.FailureReason).HasMaxLength(500).IsRequired(false);
            entity.Property(e => e.PaymentTransactionId).HasMaxLength(100).IsRequired(false);
            entity.Property(e => e.Amount).HasPrecision(18, 2);
            entity.Property(e => e.OrderId).IsRequired();
            entity.Property(e => e.CustomerId).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
        });

        modelBuilder.Entity<OfferState>(entity =>
        {
            entity.ToTable("OfferStates");
            entity.HasKey(e => e.CorrelationId);
            entity.Property(e => e.CurrentState).HasMaxLength(256);
            entity.Property(e => e.ApplicableProductIds)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList(),
                    new ValueComparer<List<string>>(
                        (c1, c2) => c1 == null && c2 == null || c1 != null && c2 != null && c1.SequenceEqual(c2),
                        c => c == null ? 0 : c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                        c => c == null ? new List<string>() : c.ToList())
                );
            entity.Property(e => e.DiscountPercentage).HasPrecision(5, 2);
        });

        modelBuilder.Entity<UserRegistrationState>(entity =>
        {
            entity.ToTable("UserRegistrationStates");
            entity.HasKey(e => e.CorrelationId);
            entity.Property(e => e.CurrentState).HasMaxLength(256);
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.UserName).HasMaxLength(256);
            entity.Property(e => e.UserId).HasMaxLength(450);
            entity.Property(e => e.WelcomeOfferId).IsRequired(false);
            entity.Property(e => e.FailureReason).HasMaxLength(500).IsRequired(false);
        });

        base.OnModelCreating(modelBuilder);
    }
}