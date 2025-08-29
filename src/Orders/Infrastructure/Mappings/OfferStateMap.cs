using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SagaPattern.Orders.Infrastructure.Sagas;

namespace SagaPattern.Orders.Infrastructure.Mappings;

public class OfferStateMap : SagaClassMap<OfferState>
{
    public void Configure(EntityTypeBuilder<OfferState> builder)
    {
        builder.ToTable("OfferStates");
        builder.HasKey(e => e.CorrelationId);

        builder.Property(e => e.CurrentState).HasMaxLength(256);
        builder.Property(e => e.ApplicableProductIds)
            .HasConversion(
                v => string.Join(',', v),
                v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList(),
                new ValueComparer<List<string>>(
                    (c1, c2) => (c1 == null && c2 == null) || (c1 != null && c2 != null && c1.SequenceEqual(c2)),
                    c => c == null ? 0 : c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                    c => c == null ? new List<string>() : c.ToList())
            );
        builder.Property(e => e.DiscountPercentage).HasPrecision(5, 2);
    }
}