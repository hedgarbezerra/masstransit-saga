using Microsoft.AspNetCore.Identity;

namespace OrderSagaExample.Common.Identity;

public class ApplicationUser : IdentityUser
{
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
}
