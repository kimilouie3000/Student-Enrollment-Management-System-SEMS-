using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SEMS.Domain.Entities;
using SEMS.Infrastructure.Data;
using SEMS.Infrastructure.Identity;
using SEMS.Web.ViewModels;

namespace SEMS.Web.Controllers;

public sealed class AccountController(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn, ApplicationDbContext db) : Controller
{
    public IActionResult Login(string? returnUrl = null) => View(new LoginViewModel { ReturnUrl = returnUrl });
    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var result = await signIn.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, false);
        if (!result.Succeeded) { ModelState.AddModelError(string.Empty, "Invalid login attempt."); return View(model); }
        var user = await users.FindByEmailAsync(model.Email);
        if (user is not null && await users.IsInRoleAsync(user, "Registrar")) return RedirectToAction("Dashboard", "Admin");
        return RedirectToAction("Dashboard", "Student");
    }

    public IActionResult Register() => View(new RegisterViewModel());
    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user = new ApplicationUser { UserName = model.Email, Email = model.Email, DisplayName = $"{model.FirstName} {model.LastName}" };
        var result = await users.CreateAsync(user, model.Password);
        if (!result.Succeeded) { foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error.Description); return View(model); }
        await users.AddToRoleAsync(user, "Student");
        db.Students.Add(new Student { UserId = user.Id, StudentNumber = model.StudentNumber, FirstName = model.FirstName, LastName = model.LastName, Email = model.Email });
        await db.SaveChangesAsync();
        await signIn.SignInAsync(user, false);
        return RedirectToAction("Dashboard", "Student");
    }

    public async Task<IActionResult> Logout() { await signIn.SignOutAsync(); return RedirectToAction("Index", "Home"); }
}
