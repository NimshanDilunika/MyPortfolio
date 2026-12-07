using MyPortfolio.Models.Entities;
using MyPortfolio.Models.ViewModels;

namespace MyPortfolio.Services
{
    public interface IPortfolioAdminService
    {
        Task<AdminUser?> ValidateAdminAsync(string username, string password);
        Task<bool> ChangePasswordAsync(string username, string currentPassword, string newPassword);
        Task<AdminDashboardViewModel> BuildDashboardAsync(string activeTab, string adminUsername);

        Task UpdateProfileAsync(SiteProfileEditViewModel model, string webRootPath);

        Task<Experience?> GetExperienceByIdAsync(int id);
        Task CreateExperienceAsync(Experience experience);
        Task<bool> UpdateExperienceAsync(Experience experience);
        Task<bool> DeleteExperienceAsync(int id);

        Task<Project?> GetProjectByIdAsync(int id);
        Task CreateProjectAsync(Project project);
        Task<bool> UpdateProjectAsync(Project project);
        Task<bool> DeleteProjectAsync(int id);

        Task<Certificate?> GetCertificateByIdAsync(int id);
        Task CreateCertificateAsync(Certificate certificate);
        Task<bool> UpdateCertificateAsync(Certificate certificate);
        Task<bool> DeleteCertificateAsync(int id);

        Task<Course?> GetCourseByIdAsync(int id);
        Task CreateCourseAsync(Course course);
        Task<bool> UpdateCourseAsync(Course course);
        Task<bool> DeleteCourseAsync(int id);

        Task<Skill?> GetSkillByIdAsync(int id);
        Task CreateSkillAsync(Skill skill);
        Task<bool> UpdateSkillAsync(Skill skill);
        Task<bool> DeleteSkillAsync(int id);

        Task<bool> DeleteContactMessageAsync(int id);
    }
}
