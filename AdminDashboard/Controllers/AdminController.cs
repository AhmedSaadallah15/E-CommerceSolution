using E_Commerce.Domain.Entities.IdentityModule;
using E_Commerce.Shared.DTOs.IdentityDTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdminDashboard.Controllers;

public class AdminController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AdminController(UserManager<ApplicationUser> userManager , SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }



    public IActionResult Login()
    {
        return View();
    }


    [HttpPost]
    public async Task<IActionResult> Login(LoginDTO loginDTO)
    {
        var user = await _userManager.FindByEmailAsync(loginDTO.Email);
        if (user is null)
        {
            ModelState.AddModelError("Login Error", "Invalid Email Or Password");
            return View(loginDTO);
        }

        var result = await _signInManager.PasswordSignInAsync(user , loginDTO.Password , false , false);
        if (!result.Succeeded || (!await _userManager.IsInRoleAsync(user,"Admin") && (!await _userManager.IsInRoleAsync(user, "SuperAdmin")))) 
        {
            ModelState.AddModelError("Login Error", "Yor Are Not Authorized");
            return View(loginDTO);
        }
        return RedirectToAction("Index" , "Home");
    }

    public async Task<IActionResult> LogOut()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Login");
    }
}
