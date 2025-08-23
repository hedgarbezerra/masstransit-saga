namespace OrderSagaExample.Common.DTOs.Users;

public class UserRegistrationRequest
{
    public UserRegistrationRequest() { }
    
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class UserRegistrationResponse
{
    public UserRegistrationResponse() { }
    
    public string Message { get; set; } = string.Empty;
    public Guid CorrelationId { get; set; }
    public bool Success { get; set; }
    public IEnumerable<string>? Errors { get; set; }
}
