using AdminDashboard.Models.RolesView;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using StackExchange.Redis;
using System.Threading.Tasks;

namespace AdminDashboard.Controllers;

public class RolesController : Controller
{
    private readonly RoleManager<IdentityRole> _roleManager;

    public RolesController(RoleManager<IdentityRole> roleManager)
    {
        _roleManager = roleManager;
    }

    public async Task<IActionResult> Index()
    {
        var roles = await _roleManager.Roles.ToListAsync();
        return View(roles);
    }

    [HttpPost]
    public async Task<IActionResult> Create(RoleViewModel roleViewModel)
    {
        var roleExists = await _roleManager.RoleExistsAsync(roleViewModel.Name);
        if (roleExists)
        {
            ModelState.AddModelError("Error", "This Role Allready Exists");
            return RedirectToAction("Index");
        }
        else
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("Error", "Can Not Create This Role");
            }
            else
            {
              await  _roleManager.CreateAsync(new IdentityRole(roleViewModel.Name));
            }
            return RedirectToAction("Index");

        }
    }


  

    public async Task<IActionResult> Edit(string id)
    {
        var role = await _roleManager.FindByIdAsync(id);
        if (role is null)
        {
            ModelState.AddModelError("Error", "This Role Is Not Exists");
            return RedirectToAction("Index");
        }
      
        var updateRoleViewModel = new UpdateRoleViewModel
        {
            Id = role.Id,
            Name = role.Name!
        };

        return View(updateRoleViewModel);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(UpdateRoleViewModel updateRole)
    {
        if (ModelState.IsValid)
        {
            var roleIsExists = await _roleManager.RoleExistsAsync(updateRole.Name);
            if (roleIsExists)
            {
                ModelState.AddModelError("Error", "This Role Cant Update It");
                return RedirectToAction("Index");
            }
            else
            {
                var role = await _roleManager.FindByIdAsync(updateRole.Id);

                role.Name = updateRole.Name;
                await _roleManager.UpdateAsync(role);
            }

        }

            return RedirectToAction("Index");
    }

    public async Task<IActionResult> Delete(string id)
    {
        var roleExists = await _roleManager.FindByIdAsync(id);

        if (roleExists is null)
        {
            ModelState.AddModelError("Error", "This Role Is Not Exists");
        }
        else
        {
          await  _roleManager.DeleteAsync(roleExists);
        }
        return RedirectToAction("Index");
    }


}
