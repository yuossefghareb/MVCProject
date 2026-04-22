using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using EFHospitalSystem.Entities;

namespace MVCHospitalProject.Controllers
{
    public class BaseController : Controller
    {
        protected readonly UserManager<ApplicationUser> _userManager;

        public BaseController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        protected async Task<string> GetUserRole()
        {
            var user = await _userManager.GetUserAsync(User);
            var roles = await _userManager.GetRolesAsync(user);
            return roles.FirstOrDefault() ?? "Patient";
        }

        protected async Task<IActionResult> RedirectToRoleDashboard()
        {
            var role = await GetUserRole();

            return role switch
            {
                "Admin" => RedirectToAction("Dashboard", "Admin"),
                "Doctor" => RedirectToAction("Dashboard", "Doctor"),
                "Patient" => RedirectToAction("Dashboard", "Patient"),
                _ => RedirectToAction("Index", "Home")
            };
        }
    }
}