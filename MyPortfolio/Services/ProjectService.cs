using Microsoft.EntityFrameworkCore;
using MyPortfolio.Data;
using MyPortfolio.Models.Entities;

namespace MyPortfolio.Services
{
    public class ProjectService : IProjectService
    {
        private readonly ApplicationDbContext _context;

        public ProjectService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Project>> GetAllProjectsAsync()
        {
            return await _context.Projects.OrderBy(p => p.DisplayOrder).ToListAsync();
        }

        public async Task<Project?> GetProjectByIdAsync(int id)
        {
            return await _context.Projects.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Skill>> GetAllSkillsAsync()
        {
            return await _context.Skills.ToListAsync();
        }

        public async Task<IEnumerable<Certificate>> GetAllCertificatesAsync()
        {
            return await _context.Certificates.OrderBy(c => c.DisplayOrder).ToListAsync();
        }

        public async Task SaveContactMessageAsync(ContactMessage message)
        {
            await _context.ContactMessages.AddAsync(message);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Course>> GetAllCoursesAsync()
        {
            return await _context.Courses
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();
        }

        public async Task<IEnumerable<Experience>> GetAllExperiencesAsync()
        {
            return await _context.Experiences
                .OrderBy(e => e.DisplayOrder)
                .ThenByDescending(e => e.StartDate)
                .ToListAsync();
        }

        public async Task<SiteProfile> GetSiteProfileAsync()
        {
            return await _context.SiteProfiles.FirstOrDefaultAsync() ?? new SiteProfile
            {
                BadgeText = "Software & ML Engineer",
                FullName = "Nimshan Tharamasinghe",
                Headline = "Building Intelligent Systems, Enterprise Applications & Data-Driven Solutions",
                Bio = "Final-year Computer Science honours student and Full-Stack Developer Intern.",
                Email = "nimshandilunika@gmail.com",
                CvFilePath = "/files/Nimshan_Tharamasinghe_CV.pdf"
            };
        }
    }
}