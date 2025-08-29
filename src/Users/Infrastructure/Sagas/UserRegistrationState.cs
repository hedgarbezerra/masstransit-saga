using MassTransit;

namespace SagaPattern.Users.Infrastructure.Sagas;

public class UserRegistrationState : SagaStateMachineInstance
{
    public string CurrentState { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public Guid? WelcomeOfferId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? FailureReason { get; set; }
    public Guid CorrelationId { get; set; }
}