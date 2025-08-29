namespace OrderSagaExample.Common.Events;

public record UserRegistrationInitiated
{
    public UserRegistrationInitiated()
    {
    }

    public UserRegistrationInitiated(Guid correlationId, string email, string userName, string password)
    {
        CorrelationId = correlationId;
        Email = email;
        UserName = userName;
        Password = password;
    }

    public Guid CorrelationId { get; init; }
    public string Email { get; init; }
    public string UserName { get; init; }
    public string Password { get; init; }
}

public record UserCreated
{
    public UserCreated()
    {
    }

    public UserCreated(Guid correlationId, string userId, string email)
    {
        CorrelationId = correlationId;
        UserId = userId;
        Email = email;
    }

    public Guid CorrelationId { get; init; }
    public string UserId { get; init; }
    public string Email { get; init; }
}

public record UserCreationFailed
{
    public UserCreationFailed()
    {
    }

    public UserCreationFailed(Guid correlationId, string email, string reason)
    {
        CorrelationId = correlationId;
        Email = email;
        Reason = reason;
    }

    public Guid CorrelationId { get; init; }
    public string Email { get; init; }
    public string Reason { get; init; }
}

public record WelcomeEmailSent
{
    public WelcomeEmailSent()
    {
    }

    public WelcomeEmailSent(Guid correlationId, string email)
    {
        CorrelationId = correlationId;
        Email = email;
    }

    public Guid CorrelationId { get; init; }
    public string Email { get; init; }
}

public record WelcomeEmailFailed
{
    public WelcomeEmailFailed()
    {
    }

    public WelcomeEmailFailed(Guid correlationId, string email, string reason)
    {
        CorrelationId = correlationId;
        Email = email;
        Reason = reason;
    }

    public Guid CorrelationId { get; init; }
    public string Email { get; init; }
    public string Reason { get; init; }
}

public record WelcomeOfferCreated
{
    public WelcomeOfferCreated()
    {
    }

    public WelcomeOfferCreated(Guid correlationId, Guid offerId, decimal discountPercentage)
    {
        CorrelationId = correlationId;
        OfferId = offerId;
        DiscountPercentage = discountPercentage;
    }

    public Guid CorrelationId { get; init; }
    public Guid OfferId { get; init; }
    public decimal DiscountPercentage { get; init; }
}

public record WelcomeOfferCreationFailed
{
    public WelcomeOfferCreationFailed()
    {
    }

    public WelcomeOfferCreationFailed(Guid correlationId, string reason)
    {
        CorrelationId = correlationId;
        Reason = reason;
    }

    public Guid CorrelationId { get; init; }
    public string Reason { get; init; }
}