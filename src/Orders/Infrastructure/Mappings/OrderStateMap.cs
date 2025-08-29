using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SagaPattern.Orders.Infrastructure.Sagas;

namespace SagaPattern.Orders.Infrastructure.Mappings;

public class OrderStateMap : SagaClassMap<OrderState>
{
    public void Configure(EntityTypeBuilder<OrderState> builder)
    {
        builder.ToTable("OrderStates");
        builder.HasKey(e => e.CorrelationId);

        builder.Property(e => e.ProductIds)
            .HasConversion(
                v => string.Join(',', v),
                v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList(),
                new ValueComparer<List<int>>(
                    (c1, c2) => (c1 == null && c2 == null) || (c1 != null && c2 != null && c1.SequenceEqual(c2)),
                    c => c == null ? 0 : c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                    c => c == null ? new List<int>() : c.ToList())
            );

        builder.Property(e => e.CurrentState).HasMaxLength(100);
        builder.Property(e => e.FailureReason).HasMaxLength(500).IsRequired(false);
        builder.Property(e => e.PaymentTransactionId).HasMaxLength(100).IsRequired(false);
        builder.Property(e => e.Amount).HasPrecision(18, 2);
        builder.Property(e => e.OrderId).IsRequired();
        builder.Property(e => e.CustomerId).IsRequired();
        builder.Property(e => e.CreatedAt).IsRequired();
    }
}