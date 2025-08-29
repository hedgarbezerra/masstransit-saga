namespace SagaPattern.Users.Common.Events;

public record EventUserRegistrationInitiated
{
    public EventUserRegistrationInitiated()
    {
    }

    public EventUserRegistrationInitiated(Guid correlationId, string email, string userName, string password)
    {
        CorrelationId = correlationId;
        Email = email;
        UserName = userName;
        Password = password;
    }

    public Guid CorrelationId { get; init; }
    public string Email { get; init; } = string.Empty;
    public string UserName { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}

public record EventUserCreated
{
    public EventUserCreated()
    {
    }

    public EventUserCreated(Guid correlationId, string userId, string email)
    {
        CorrelationId = correlationId;
        UserId = userId;
        Email = email;
    }

    public Guid CorrelationId { get; init; }
    public string UserId { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
}

public record EventUserCreationFailed
{
    public EventUserCreationFailed()
    {
    }

    public EventUserCreationFailed(Guid correlationId, string email, string reason)
    {
        CorrelationId = correlationId;
        Email = email;
        Reason = reason;
    }

    public Guid CorrelationId { get; init; }
    public string Email { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
}

public record EventWelcomeEmailSent
{
    public EventWelcomeEmailSent()
    {
    }

    public EventWelcomeEmailSent(Guid correlationId, string email, string userName)
    {
        CorrelationId = correlationId;
        Email = email;
        UserName = userName;
    }

    public Guid CorrelationId { get; init; }
    public string Email { get; init; } = string.Empty;
    public string UserName { get; init; } = string.Empty;
}

public record EventWelcomeEmailFailed
{
    public EventWelcomeEmailFailed()
    {
    }

    public EventWelcomeEmailFailed(Guid correlationId, string email, string reason)
    {
        CorrelationId = correlationId;
        Email = email;
        Reason = reason;
    }

    public Guid CorrelationId { get; init; }
    public string Email { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
}

public record EventRegistrationConfirmationEmailSent
{
    public EventRegistrationConfirmationEmailSent()
    {
    }

    public EventRegistrationConfirmationEmailSent(Guid correlationId, string email, string userName, DateTime sentDate)
    {
        CorrelationId = correlationId;
        Email = email;
        UserName = userName;
        SentDate = sentDate;
    }

    public Guid CorrelationId { get; init; }
    public string Email { get; init; } = string.Empty;
    public string UserName { get; init; } = string.Empty;
    public DateTime SentDate { get; init; }
}

public record EventRegistrationFailedEmailSent
{
    public EventRegistrationFailedEmailSent()
    {
    }

    public EventRegistrationFailedEmailSent(Guid correlationId, string email, string reason, DateTime sentDate)
    {
        CorrelationId = correlationId;
        Email = email;
        Reason = reason;
        SentDate = sentDate;
    }

    public Guid CorrelationId { get; init; }
    public string Email { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
    public DateTime SentDate { get; init; }
}

public record EventWelcomeOfferEmailSent
{
    public EventWelcomeOfferEmailSent()
    {
    }

    public EventWelcomeOfferEmailSent(Guid correlationId, string email, string userName, string offerId,
        decimal discountPercentage, DateTime sentDate)
    {
        CorrelationId = correlationId;
        Email = email;
        UserName = userName;
        OfferId = offerId;
        DiscountPercentage = discountPercentage;
        SentDate = sentDate;
    }

    public Guid CorrelationId { get; init; }
    public string Email { get; init; } = string.Empty;
    public string UserName { get; init; } = string.Empty;
    public string OfferId { get; init; } = string.Empty;
    public decimal DiscountPercentage { get; init; }
    public DateTime SentDate { get; init; }
}

public record EventWelcomeOfferCreated
{
    public EventWelcomeOfferCreated()
    {
    }

    public EventWelcomeOfferCreated(Guid correlationId, Guid offerId, decimal discountPercentage)
    {
        CorrelationId = correlationId;
        OfferId = offerId;
        DiscountPercentage = discountPercentage;
    }

    public Guid CorrelationId { get; init; }
    public Guid OfferId { get; init; }
    public decimal DiscountPercentage { get; init; }
}

public record EventWelcomeOfferCreationFailed
{
    public EventWelcomeOfferCreationFailed()
    {
    }

    public EventWelcomeOfferCreationFailed(Guid correlationId, string reason)
    {
        CorrelationId = correlationId;
        Reason = reason;
    }

    public Guid CorrelationId { get; init; }
    public string Reason { get; init; } = string.Empty;
}