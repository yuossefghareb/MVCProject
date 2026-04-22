using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using EFHospitalSystem.Entities;

namespace MVCHospitalProject.Controllers
{
    public class HomeController : BaseController
    {
        public HomeController(UserManager<ApplicationUser> userManager) : base(userManager)
        {
        }

        [Authorize]
        public async Task<IActionResult> Index()
        {
            // ????? ???????? ??? ??? Role
            return await RedirectToRoleDashboard();
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}