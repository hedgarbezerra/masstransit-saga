namespace SagaPattern.Users.Common.Commands;

public record SendWelcomeEmail
{
    public SendWelcomeEmail()
    {
    }

    public SendWelcomeEmail(Guid correlationId, string email, string userName)
    {
        CorrelationId = correlationId;
        Email = email;
        UserName = userName;
    }

    public Guid CorrelationId { get; init; }
    public string Email { get; init; }
    public string UserName { get; init; }
}