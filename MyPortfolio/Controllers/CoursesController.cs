using Microsoft.AspNetCore.Mvc;
using MyPortfolio.Services;

namespace MyPortfolio.Controllers
{
    public class CoursesController : Controller
    {
        private readonly IProjectService _projectService;

        public CoursesController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var courses = await _projectService.GetAllCoursesAsync();
            return View(courses);
        }
    }
}