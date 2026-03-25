using Microsoft.AspNetCore.Identity;

namespace E_Commerce.Domain.Entities.IdentityModule;

public class ApplicationUser : IdentityUser
{

  
    public string DisplayName { get; set; } = default!;
    public string? OtpCode { get; set; }       
    public DateTime? OtpExpiry { get; set; }
    public Address? Address { get; set; }


}
