using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.IdentityModule;
using E_Commerce.Persistence.IdentityData.DbContexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace E_Commerce.Persistence.IdentityData.DataSeed;

public class IdentityDataInitializer : IDataInitializer
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ILogger<IdentityDataInitializer> _logger;

    public IdentityDataInitializer( UserManager<ApplicationUser> userManager ,
        RoleManager<IdentityRole> roleManager ,
        ILogger<IdentityDataInitializer> logger
        )
    {
        
        _userManager = userManager;
        _roleManager = roleManager;
        _logger = logger;
    }

    public async Task InitializeAsync()
    {
        try
        {
            if (!_roleManager.Roles.Any())
            {
              await  _roleManager.CreateAsync(new IdentityRole("Admin"));
              await  _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
            }

            if (!_userManager.Users.Any())
            {
                var User1 = new ApplicationUser()
                {
                    DisplayName = "Mohamed Tarek",
                    UserName = "MohamedTarek",
                    Email = "MohamedTarek@gmail.com",
                    PhoneNumber = "0123456789"
                };
                var User2 = new ApplicationUser()
                {
                    DisplayName = "Salma Tarek",
                    UserName = "SalmaTarek",
                    Email = "SalmaTarek@gmail.com",
                    PhoneNumber = "0123456788"
                };
               await _userManager.CreateAsync(User1 , "P@ssw0rd");
               await _userManager.CreateAsync(User2 , "P@ssw0rd");
               await _userManager.AddToRoleAsync(User1 , "Admin");
               await _userManager.AddToRoleAsync(User2 , "SuperAdmin");
            }
        }
        catch (Exception ex)
        {

            _logger.LogError($"Error Seeding Identity {ex}");
        }
    }
}
