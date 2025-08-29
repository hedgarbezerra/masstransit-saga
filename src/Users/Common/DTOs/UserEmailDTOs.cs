namespace SagaPattern.Users.Common.DTOs;

public record WelcomeEmailRequestDto
{
    public string Email { get; init; } = string.Empty;
    public string UserName { get; init; } = string.Empty;
    public DateTime RegistrationDate { get; init; }
    public string? WelcomeMessage { get; init; }
}

public record RegistrationConfirmationEmailRequestDto
{
    public string Email { get; init; } = string.Empty;
    public string UserName { get; init; } = string.Empty;
    public DateTime RegistrationDate { get; init; }
    public string ConfirmationLink { get; init; } = string.Empty;
}

public record RegistrationFailedEmailRequestDto
{
    public string Email { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
    public DateTime FailureDate { get; init; }
    public string? SupportContact { get; init; }
}

public record WelcomeOfferEmailRequestDto
{
    public string Email { get; init; } = string.Empty;
    public string UserName { get; init; } = string.Empty;
    public string OfferId { get; init; } = string.Empty;
    public decimal DiscountPercentage { get; init; }
    public DateTime ValidUntil { get; init; }
    public List<string> ApplicableProducts { get; init; } = [];
}