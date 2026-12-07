
using MyPortfolio.Models.Entities;

namespace MyPortfolio.Services
{
    public interface IProjectService
    {
        Task<IEnumerable<Project>> GetAllProjectsAsync();
        Task<Project?> GetProjectByIdAsync(int id);
        Task<IEnumerable<Skill>> GetAllSkillsAsync();
        Task<IEnumerable<Certificate>> GetAllCertificatesAsync();
        Task<IEnumerable<Course>> GetAllCoursesAsync();
        Task<IEnumerable<Experience>> GetAllExperiencesAsync();
        Task<SiteProfile> GetSiteProfileAsync();
        Task SaveContactMessageAsync(ContactMessage message);
    }
}