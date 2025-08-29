using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SagaPattern.Users.Infrastructure.Sagas;

namespace SagaPattern.Users.Infrastructure.Mappings;

public class UserRegistrationStateMap : SagaClassMap<UserRegistrationState>
{
    public void Configure(EntityTypeBuilder<UserRegistrationState> builder)
    {
        builder.ToTable("UserRegistrationStates");
        builder.HasKey(e => e.CorrelationId);

        builder.Property(e => e.CurrentState).HasMaxLength(256);
        builder.Property(e => e.Email).HasMaxLength(256);
        builder.Property(e => e.UserName).HasMaxLength(256);
        builder.Property(e => e.UserId).HasMaxLength(450);
        builder.Property(e => e.WelcomeOfferId).IsRequired(false);
        builder.Property(e => e.FailureReason).HasMaxLength(500).IsRequired(false);
    }
}