namespace OrderSagaExample.ConsoleSagaDemo.Models;

public enum UserRegistrationSagaStatus
{
    Created,
    AwaitingUserCreation,
    AwaitingWelcomeEmail,
    AwaitingWelcomeOffer,
    UserCreationFailed,
    EmailFailed,
    OfferFailed,
    Completed
}

public class UserRegistrationSagaState
{
    public Guid CorrelationId { get; set; }
    public UserRegistrationSagaStatus Status { get; set; }
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public Guid? WelcomeOfferId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? FailureReason { get; set; }
    public List<string> CompletedSteps { get; set; } = new();
    public List<string> FailedSteps { get; set; } = new();
}
