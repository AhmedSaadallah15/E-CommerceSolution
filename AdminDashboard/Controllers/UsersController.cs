using AdminDashboard.Models.RolesView;
using AdminDashboard.Models.UserView;
using E_Commerce.Domain.Entities.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdminDashboard.Controllers;

public class UsersController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UsersController(UserManager<ApplicationUser> userManager , RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }


    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users.ToListAsync();

        var userViewModels = new List<UserViewModel>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);

            userViewModels.Add(new UserViewModel
            {
                Id = user.Id,
                DisplayName = user.DisplayName,
                Username = user.UserName!,
                Email = user.Email!,
                Roles = roles
            });
        }
            return View(userViewModels);
    }

    public async Task<IActionResult> Edit(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        var roles = await _roleManager.Roles.ToListAsync();

        var model = new UserRoleViewModel
        {
            UserId = id,
            UserName = user.UserName!,
            Roles = new List<UpdateRoleViewModel>()
        };

        foreach (var role in roles)
        {
            model.Roles.Add(new UpdateRoleViewModel
            {
                Id = role.Id,
                Name = role.Name!,
                IsSelected = await _userManager.IsInRoleAsync(user, role.Name!)
            });
        }

        return View(model);

    }


    [HttpPost]
    public async Task<IActionResult> Edit(UserRoleViewModel userRoleViewModel)
    {
        var user = await _userManager.FindByIdAsync(userRoleViewModel.UserId);

        var roles = await _userManager.GetRolesAsync(user);

        foreach (var role in userRoleViewModel.Roles)
        {
            if (roles.Contains(role.Name) && !role.IsSelected)
            {
                await _userManager.RemoveFromRoleAsync(user, role.Name!);
            }
            else if (!roles.Contains(role.Name) && role.IsSelected)
            {
                await _userManager.AddToRoleAsync(user, role.Name!);
            }
        }

        return RedirectToAction("Index");
    }




}
