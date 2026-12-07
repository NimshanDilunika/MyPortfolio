using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyPortfolio.Models.Entities;
using MyPortfolio.Models.ViewModels;
using MyPortfolio.Services;

namespace MyPortfolio.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly IPortfolioAdminService _adminService;
        private readonly IWebHostEnvironment _env;

        public AdminController(IPortfolioAdminService adminService, IWebHostEnvironment env)
        {
            _adminService = adminService;
            _env = env;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(new AdminLoginViewModel { ReturnUrl = returnUrl });
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(AdminLoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var admin = await _adminService.ValidateAdminAsync(model.Username, model.Password);
            if (admin == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid username or password.");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, admin.Username),
                new(ClaimTypes.Role, "Admin")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return LocalRedirect(model.ReturnUrl);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public async Task<IActionResult> Index(string tab = "experiences")
        {
            var username = User.Identity?.Name ?? "admin";
            var vm = await _adminService.BuildDashboardAsync(tab, username);
            return View(vm);
        }

        // --- Profile & CV ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile([Bind(Prefix = "Profile")] SiteProfileEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please complete all required profile fields with valid values.";
                return RedirectToAction(nameof(Index), new { tab = "profile" });
            }

            try
            {
                await _adminService.UpdateProfileAsync(model, _env.WebRootPath);
                TempData["SuccessMessage"] = "Profile and CV updated successfully.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index), new { tab = "profile" });
        }

        // --- Experience CRUD ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateExperience(Experience experience)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill in all required Experience fields.";
                return RedirectToAction(nameof(Index), new { tab = "experiences" });
            }

            await _adminService.CreateExperienceAsync(experience);
            TempData["SuccessMessage"] = "Experience added successfully.";
            return RedirectToAction(nameof(Index), new { tab = "experiences" });
        }

        [HttpGet]
        public async Task<IActionResult> EditExperience(int id)
        {
            var exp = await _adminService.GetExperienceByIdAsync(id);
            if (exp == null) return NotFound();
            return View(exp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditExperience(Experience experience)
        {
            if (!ModelState.IsValid) return View(experience);
            if (!await _adminService.UpdateExperienceAsync(experience)) return NotFound();
            TempData["SuccessMessage"] = "Experience updated successfully.";
            return RedirectToAction(nameof(Index), new { tab = "experiences" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteExperience(int id)
        {
            await _adminService.DeleteExperienceAsync(id);
            TempData["SuccessMessage"] = "Experience deleted.";
            return RedirectToAction(nameof(Index), new { tab = "experiences" });
        }

        // --- Project CRUD ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProject(Project project)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill in all required Project fields.";
                return RedirectToAction(nameof(Index), new { tab = "projects" });
            }

            await _adminService.CreateProjectAsync(project);
            TempData["SuccessMessage"] = "Project added successfully.";
            return RedirectToAction(nameof(Index), new { tab = "projects" });
        }

        [HttpGet]
        public async Task<IActionResult> EditProject(int id)
        {
            var project = await _adminService.GetProjectByIdAsync(id);
            if (project == null) return NotFound();
            return View(project);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProject(Project project)
        {
            if (!ModelState.IsValid) return View(project);
            if (!await _adminService.UpdateProjectAsync(project)) return NotFound();
            TempData["SuccessMessage"] = "Project updated successfully.";
            return RedirectToAction(nameof(Index), new { tab = "projects" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProject(int id)
        {
            await _adminService.DeleteProjectAsync(id);
            TempData["SuccessMessage"] = "Project deleted.";
            return RedirectToAction(nameof(Index), new { tab = "projects" });
        }

        // --- Certificate CRUD ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCertificate(Certificate certificate)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill in all required Certificate fields.";
                return RedirectToAction(nameof(Index), new { tab = "certificates" });
            }

            await _adminService.CreateCertificateAsync(certificate);
            TempData["SuccessMessage"] = "Certificate added successfully.";
            return RedirectToAction(nameof(Index), new { tab = "certificates" });
        }

        [HttpGet]
        public async Task<IActionResult> EditCertificate(int id)
        {
            var cert = await _adminService.GetCertificateByIdAsync(id);
            if (cert == null) return NotFound();
            return View(cert);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCertificate(Certificate certificate)
        {
            if (!ModelState.IsValid) return View(certificate);
            if (!await _adminService.UpdateCertificateAsync(certificate)) return NotFound();
            TempData["SuccessMessage"] = "Certificate updated successfully.";
            return RedirectToAction(nameof(Index), new { tab = "certificates" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCertificate(int id)
        {
            await _adminService.DeleteCertificateAsync(id);
            TempData["SuccessMessage"] = "Certificate deleted.";
            return RedirectToAction(nameof(Index), new { tab = "certificates" });
        }

        // --- Course CRUD ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCourse(Course course)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill in all required Course fields.";
                return RedirectToAction(nameof(Index), new { tab = "courses" });
            }

            await _adminService.CreateCourseAsync(course);
            TempData["SuccessMessage"] = "Course added successfully.";
            return RedirectToAction(nameof(Index), new { tab = "courses" });
        }

        [HttpGet]
        public async Task<IActionResult> EditCourse(int id)
        {
            var course = await _adminService.GetCourseByIdAsync(id);
            if (course == null) return NotFound();
            return View(course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCourse(Course course)
        {
            if (!ModelState.IsValid) return View(course);
            if (!await _adminService.UpdateCourseAsync(course)) return NotFound();
            TempData["SuccessMessage"] = "Course updated successfully.";
            return RedirectToAction(nameof(Index), new { tab = "courses" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            await _adminService.DeleteCourseAsync(id);
            TempData["SuccessMessage"] = "Course deleted.";
            return RedirectToAction(nameof(Index), new { tab = "courses" });
        }

        // --- Skill CRUD ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSkill(Skill skill)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please enter both Skill Category and Name.";
                return RedirectToAction(nameof(Index), new { tab = "skills" });
            }

            await _adminService.CreateSkillAsync(skill);
            TempData["SuccessMessage"] = "Skill added successfully.";
            return RedirectToAction(nameof(Index), new { tab = "skills" });
        }

        [HttpGet]
        public async Task<IActionResult> EditSkill(int id)
        {
            var skill = await _adminService.GetSkillByIdAsync(id);
            if (skill == null) return NotFound();
            return View(skill);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditSkill(Skill skill)
        {
            if (!ModelState.IsValid) return View(skill);
            if (!await _adminService.UpdateSkillAsync(skill)) return NotFound();
            TempData["SuccessMessage"] = "Skill updated successfully.";
            return RedirectToAction(nameof(Index), new { tab = "skills" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSkill(int id)
        {
            await _adminService.DeleteSkillAsync(id);
            TempData["SuccessMessage"] = "Skill deleted.";
            return RedirectToAction(nameof(Index), new { tab = "skills" });
        }

        // --- Contact Messages ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteMessage(int id)
        {
            await _adminService.DeleteContactMessageAsync(id);
            TempData["SuccessMessage"] = "Message deleted.";
            return RedirectToAction(nameof(Index), new { tab = "messages" });
        }

        // --- Security / Password ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Password must be at least 6 characters and confirmation must match.";
                return RedirectToAction(nameof(Index), new { tab = "security" });
            }

            var username = User.Identity?.Name ?? "admin";
            var ok = await _adminService.ChangePasswordAsync(username, model.CurrentPassword, model.NewPassword);
            if (!ok)
            {
                TempData["ErrorMessage"] = "Current password is incorrect.";
                return RedirectToAction(nameof(Index), new { tab = "security" });
            }

            TempData["SuccessMessage"] = "Admin password updated successfully.";
            return RedirectToAction(nameof(Index), new { tab = "security" });
        }
    }
}
