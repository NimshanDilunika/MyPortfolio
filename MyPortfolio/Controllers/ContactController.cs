using Microsoft.AspNetCore.Mvc;
using MyPortfolio.Models.Entities;
using MyPortfolio.Models.ViewModels;
using MyPortfolio.Services;

namespace MyPortfolio.Controllers
{
    public class ContactController : Controller
    {
        private readonly IProjectService _projectService;
        private readonly IEmailService _emailService;

        public ContactController(IProjectService projectService, IEmailService emailService)
        {
            _projectService = projectService;
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new ContactFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ContactFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // 1. Save to Database (backup copy)
            var message = new ContactMessage
            {
                Name = model.Name,
                Email = model.Email,
                Subject = model.Subject,
                Message = model.Message,
                SubmittedAt = DateTime.UtcNow
            };
            await _projectService.SaveContactMessageAsync(message);

            // 2. Dispatch Email directly to your personal inbox
            try
            {
                await _emailService.SendEmailAsync(model.Name, model.Email, model.Subject, model.Message);
                TempData["SuccessMessage"] = "Thank you! Your message has been sent successfully.";
            }
            catch (Exception ex)
            {
                // Display the real underlying error directly on screen for debugging
                TempData["SuccessMessage"] = $"Mail Error: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}