using Microsoft.AspNetCore.Identity;

namespace SagaPattern.Users.Common.Entities;

public class ApplicationUser : IdentityUser
{
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
}