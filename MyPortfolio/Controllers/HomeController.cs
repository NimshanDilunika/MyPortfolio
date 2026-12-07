using Microsoft.AspNetCore.Mvc;
using MyPortfolio.Models.ViewModels;
using MyPortfolio.Services;

namespace MyPortfolio.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProjectService _projectService;
        private readonly IWebHostEnvironment _env;

        public HomeController(IProjectService projectService, IWebHostEnvironment env)
        {
            _projectService = projectService;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var profile = await _projectService.GetSiteProfileAsync();
            var experiences = await _projectService.GetAllExperiencesAsync();
            var projects = await _projectService.GetAllProjectsAsync();
            var skills = await _projectService.GetAllSkillsAsync();
            var certs = await _projectService.GetAllCertificatesAsync();
            var courses = await _projectService.GetAllCoursesAsync();

            var viewModel = new HomeViewModel
            {
                Profile = profile,
                Experiences = experiences,
                Projects = projects,
                SkillsGrouped = skills.ToLookup(s => s.Category),
                Certificates = certs,
                Courses = courses
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Resume(bool download = false)
        {
            const string downloadFileName = "Nimshan_Resume.pdf";
            var profile = await _projectService.GetSiteProfileAsync();
            var relativePath = string.IsNullOrWhiteSpace(profile.CvFilePath)
                ? "files/Nimshan_Tharamasinghe_CV.pdf"
                : profile.CvFilePath.TrimStart('~', '/');

            var webRoot = Path.GetFullPath(_env.WebRootPath);
            var physicalPath = Path.GetFullPath(Path.Combine(webRoot, relativePath.Replace('/', Path.DirectorySeparatorChar)));

            if (!physicalPath.StartsWith(webRoot, StringComparison.OrdinalIgnoreCase) || !System.IO.File.Exists(physicalPath))
            {
                physicalPath = Path.Combine(webRoot, "files", "Nimshan_Tharamasinghe_CV.pdf");
            }

            if (!System.IO.File.Exists(physicalPath))
            {
                return NotFound("Resume file not found.");
            }

            if (download)
            {
                return PhysicalFile(physicalPath, "application/pdf", downloadFileName);
            }

            Response.Headers.ContentDisposition = $"inline; filename=\"{downloadFileName}\"";
            return PhysicalFile(physicalPath, "application/pdf");
        }
    }
}