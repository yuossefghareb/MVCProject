using EFHospitalSystem.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Repositories;
using ViewModel.Doctor;
using ViewModel.User;

namespace MVCHospitalProject.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        ISpecialtyRepository specialtyRepository;
        IDoctorRepository doctorRepository;
        IPatientRepository patientRepository;

        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(UserManager<ApplicationUser> userManger,
            ISpecialtyRepository specialtyRepository,
            SignInManager<ApplicationUser> signInManager,
            IDoctorRepository doctorRepository,
            IPatientRepository patientRepository
            )
        {
            _userManager = userManger;
            _signInManager = signInManager;
            this.specialtyRepository = specialtyRepository;
            this.doctorRepository = doctorRepository;
            this.patientRepository = patientRepository;
        }

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
           
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToRoleDashboard();
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
                return View(model);

            // البحث عن المستخدم بـ Username أو Email
            var user = await _userManager.FindByNameAsync(model.UsernameOrEmail);
            if (user == null)
            {
                user = await _userManager.FindByEmailAsync(model.UsernameOrEmail);
            }

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid username/email or password.");
                return View(model);
            }

            // التحقق من أن الحساب نشط
            if (!user.IsActive)
            {
                ModelState.AddModelError("", "Your account has been deactivated. Please contact support.");
                return View(model);
            }

            // محاولة تسجيل الدخول
            var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                // تحديث آخر تاريخ تسجيل دخول
                user.LastLoginDate = DateTime.Now;
                await _userManager.UpdateAsync(user);

                TempData["SuccessMessage"] = $"Welcome back, {user.FullName}!";

                // التوجيه حسب الـ ReturnUrl أو الـ Role
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                // التوجيه حسب الـ Role
                return await RedirectToRoleDashboard(user);
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError("", "Account locked out. Please try again later.");
            }
            else if (result.IsNotAllowed)
            {
                ModelState.AddModelError("", "Login not allowed. Please confirm your email.");
            }
            else
            {
                ModelState.AddModelError("", "Invalid password.");
            }

            return View(model);
        }
        

        [HttpGet]
        public IActionResult RegisterDoctor()
        {
            List<Specialty> specialties = specialtyRepository.GetAll().ToList();

            // ✅ الطريقة الصحيحة: استخدم Model بدل ViewBag
            var model = new DoctorRegisterViewModel
            {
                Specialties = specialties
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> RegisterDoctor(DoctorRegisterViewModel doctorRegisterViewModel)
        {
            // تعبئة التخصصات في حالة فشل الـ Validation الأولي
            if (!ModelState.IsValid)
            {
                doctorRegisterViewModel.Specialties = specialtyRepository.GetAll().ToList();
                return View(doctorRegisterViewModel);
            }

            if (await _userManager.FindByEmailAsync(doctorRegisterViewModel.Email) != null)
            {
                ModelState.AddModelError("Email", "This email is already registered");
                doctorRegisterViewModel.Specialties = specialtyRepository.GetAll().ToList();
                return View(doctorRegisterViewModel);
            }

            if (await _userManager.Users.AnyAsync(u => u.NationalId == doctorRegisterViewModel.NationalId))
            {
                ModelState.AddModelError("NationalId", "This National ID is already registered");
                doctorRegisterViewModel.Specialties = specialtyRepository.GetAll().ToList();
                return View(doctorRegisterViewModel);
            }

            var user = new ApplicationUser
            {
                UserName = doctorRegisterViewModel.Username,
                Email = doctorRegisterViewModel.Email,
                FullName = doctorRegisterViewModel.FullName,
                NationalId = doctorRegisterViewModel.NationalId,
                DateOfBirth = doctorRegisterViewModel.DateOfBirth,
                Gender = doctorRegisterViewModel.Gender,
               

                
                ProfileImage = "/images/default.png",

                CreatedAt = DateTime.Now,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, doctorRegisterViewModel.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                // ✅ الطريقة الصحيحة لإرجاع التخصصات باستخدام الـ Model وليس ViewBag
                doctorRegisterViewModel.Specialties = specialtyRepository.GetAll().ToList();
                return View(doctorRegisterViewModel);
            }

            // إضافة الرول
            await _userManager.AddToRoleAsync(user, "Doctor");

            var doctor = new Doctor
            {
                UserId = user.Id,
                SpecialtyID = doctorRegisterViewModel.SpecialtyID,
                LicenseNumber = doctorRegisterViewModel.LicenseNumber,
                HireDate = DateTime.Today.AddYears(-doctorRegisterViewModel.YearsOfExperience),
                HourRate = (double)doctorRegisterViewModel.HourRate
            };

            doctorRepository.Add(doctor);
            doctorRepository.Save();

            await _signInManager.SignInAsync(user, isPersistent: false);

            TempData["SuccessMessage"] = $"Welcome Dr. {user.FullName}! Your account has been created successfully.";

            return RedirectToAction("login"); 
        }
        [HttpGet]
        public IActionResult RegisterPatient()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterPatient(PatientRegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            //// الخطوة 1: التحقق من uniqueness
            if (await _userManager.FindByNameAsync(model.Username) != null)
            {
                ModelState.AddModelError("Username", "This username is already taken");
                return View(model);
            }

            if (await _userManager.FindByEmailAsync(model.Email) != null)
            {
                ModelState.AddModelError("Email", "This email is already registered");
                return View(model);
            }

            if (await _userManager.Users.AnyAsync(u => u.NationalId == model.NationalId))
            {
                ModelState.AddModelError("NationalId", "This National ID is already registered");
                return View(model);
            }


            // الخطوة 2: إنشاء ApplicationUser
            var user = new ApplicationUser
            {
                UserName = model.Username,
                Email = model.Email,
                FullName = model.FullName,
                NationalId = model.NationalId,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                ProfileImage = "/images/default.png",
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(model);
            }

            // الخطوة 3: إضافة Role
            await _userManager.AddToRoleAsync(user, "Patient");

            // الخطوة 4: إنشاء Patient record
            var patient = new Patient
            {
                UserId = user.Id,  // ربط الـ Patient بالـ User
                BloodType = model.BloodType
            };

            patientRepository.Add(patient);
           patientRepository.Save();

            // الخطوة 5: تسجيل الدخول
            await _signInManager.SignInAsync(user, isPersistent: false);

            TempData["SuccessMessage"] = $"Welcome {user.FullName}! Your account has been created successfully.";
            return RedirectToAction("login");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            TempData["SuccessMessage"] = "You have been logged out successfully.";
            return RedirectToAction("Login");
        }

        private IActionResult RedirectToRoleDashboard()
        {
            if (User.IsInRole("Admin"))
                return RedirectToAction("Dashboard", "Admin");

            if (User.IsInRole("Doctor"))
                return RedirectToAction("Dashboard", "Doctor");

            if (User.IsInRole("Patient"))
                return RedirectToAction("Dashboard", "Patient");

            return RedirectToAction("Index", "Home");
        }

        
        private async Task<IActionResult> RedirectToRoleDashboard(ApplicationUser user)
        {
            if (await _userManager.IsInRoleAsync(user, "Admin"))
                return RedirectToAction("Dashboard", "Admin");

            if (await _userManager.IsInRoleAsync(user, "Doctor"))
                return RedirectToAction("Dashboard", "Doctor");

            if (await _userManager.IsInRoleAsync(user, "Patient"))
                return RedirectToAction("Dashboard", "Patient");

            return RedirectToAction("Index", "Home");
        }


    }
}
