using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CommunityLibraryDesk.MVC.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller {
    private readonly RoleManager<IdentityRole> _roleManager;

    public AdminController(RoleManager<IdentityRole> roleManager) {
        _roleManager = roleManager;
    }
    
    public async Task<IActionResult> Index() {
        var roles = await _roleManager.Roles.ToListAsync();
        return View(roles);
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateRole(string roleName) {
        if (string.IsNullOrWhiteSpace(roleName)) {
            ModelState.AddModelError("", "Role empty.");
            return View("Index", await _roleManager.Roles.ToListAsync());
        }

        var roleExists = await _roleManager.RoleExistsAsync(roleName);
        if (!roleExists) {
            var result = await _roleManager.CreateAsync(new IdentityRole(roleName));
            if (result.Succeeded) {
                return RedirectToAction("Index");
            }
            
            foreach (var error in result.Errors) {
                ModelState.AddModelError("", error.Description);
            }
        } else {
            ModelState.AddModelError("", "Role already exists");
        }
        
        return View("Index", await _roleManager.Roles.ToListAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteRole(string roleId) {
        var role = await _roleManager.FindByIdAsync(roleId);
        
        if (role == null) {
            return NotFound();
        }

        if (role.Name == "Admin") {
            ModelState.AddModelError("", "Cant delete admin");
            return View("Index", await _roleManager.Roles.ToListAsync());
        } 

        await _roleManager.DeleteAsync(role);
        
        return RedirectToAction("Index");
    }
}