using Microsoft.EntityFrameworkCore;
using MyPortfolio.Data;
using MyPortfolio.Models.Entities;
using MyPortfolio.Models.ViewModels;

namespace MyPortfolio.Services
{
    public class PortfolioAdminService : IPortfolioAdminService
    {
        private readonly ApplicationDbContext _context;

        public PortfolioAdminService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AdminUser?> ValidateAdminAsync(string username, string password)
        {
            var normalized = username.Trim();
            var admin = await _context.AdminUsers
                .FirstOrDefaultAsync(u => u.Username == normalized);

            if (admin == null || !PasswordSecurity.VerifyPassword(password, admin.PasswordHash))
            {
                return null;
            }

            return admin;
        }

        public async Task<bool> ChangePasswordAsync(string username, string currentPassword, string newPassword)
        {
            var admin = await ValidateAdminAsync(username, currentPassword);
            if (admin == null) return false;

            admin.PasswordHash = PasswordSecurity.HashPassword(newPassword);
            admin.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<AdminDashboardViewModel> BuildDashboardAsync(string activeTab, string adminUsername)
        {
            var profileEntity = await _context.SiteProfiles.FirstOrDefaultAsync() ?? new SiteProfile();
            return new AdminDashboardViewModel
            {
                ActiveTab = activeTab,
                AdminUsername = adminUsername,
                Profile = new SiteProfileEditViewModel
                {
                    Id = profileEntity.Id,
                    BadgeText = profileEntity.BadgeText,
                    FullName = profileEntity.FullName,
                    Headline = profileEntity.Headline,
                    Bio = profileEntity.Bio,
                    Email = profileEntity.Email,
                    Phone = profileEntity.Phone,
                    GitHubUrl = profileEntity.GitHubUrl,
                    LinkedInUrl = profileEntity.LinkedInUrl,
                    Location = profileEntity.Location,
                    CvFilePath = string.IsNullOrWhiteSpace(profileEntity.CvFilePath)
                        ? "/files/Nimshan_Tharamasinghe_CV.pdf"
                        : profileEntity.CvFilePath,
                    ProfileImagePath = profileEntity.ProfileImagePath
                },
                Experiences = await _context.Experiences
                    .OrderBy(e => e.DisplayOrder)
                    .ThenByDescending(e => e.StartDate)
                    .ToListAsync(),
                Projects = await _context.Projects
                    .OrderBy(p => p.DisplayOrder)
                    .ToListAsync(),
                Certificates = await _context.Certificates
                    .OrderBy(c => c.DisplayOrder)
                    .ToListAsync(),
                Courses = await _context.Courses
                    .OrderBy(c => c.DisplayOrder)
                    .ToListAsync(),
                Skills = await _context.Skills
                    .OrderBy(s => s.Category)
                    .ThenBy(s => s.Name)
                    .ToListAsync(),
                Messages = await _context.ContactMessages
                    .OrderByDescending(m => m.SubmittedAt)
                    .ToListAsync()
            };
        }

        public async Task UpdateProfileAsync(SiteProfileEditViewModel model, string webRootPath)
        {
            var profile = await _context.SiteProfiles.FirstOrDefaultAsync();
            if (profile == null)
            {
                profile = new SiteProfile();
                await _context.SiteProfiles.AddAsync(profile);
            }

            profile.BadgeText = model.BadgeText.Trim();
            profile.FullName = model.FullName.Trim();
            profile.Headline = model.Headline.Trim();
            profile.Bio = model.Bio.Trim();
            profile.Email = model.Email.Trim();
            profile.Phone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone.Trim();
            profile.GitHubUrl = string.IsNullOrWhiteSpace(model.GitHubUrl) ? null : model.GitHubUrl.Trim();
            profile.LinkedInUrl = string.IsNullOrWhiteSpace(model.LinkedInUrl) ? null : model.LinkedInUrl.Trim();
            profile.Location = string.IsNullOrWhiteSpace(model.Location) ? null : model.Location.Trim();

            if (model.CvFile != null && model.CvFile.Length > 0)
            {
                var ext = Path.GetExtension(model.CvFile.FileName).ToLowerInvariant();
                if (ext != ".pdf")
                {
                    throw new InvalidOperationException("Only PDF files are supported for the CV.");
                }

                var filesDir = Path.Combine(webRootPath, "files");
                Directory.CreateDirectory(filesDir);
                var fileName = $"CV_{DateTime.UtcNow:yyyyMMddHHmmss}.pdf";
                var fullPath = Path.Combine(filesDir, fileName);

                await using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await model.CvFile.CopyToAsync(stream);
                }

                profile.CvFilePath = $"/files/{fileName}";
            }
            else if (!string.IsNullOrWhiteSpace(model.CvFilePath))
            {
                profile.CvFilePath = model.CvFilePath.Trim();
            }

            if (model.RemoveProfileImage)
            {
                profile.ProfileImagePath = null;
            }
            else if (model.ProfileImage != null && model.ProfileImage.Length > 0)
            {
                var imgExt = Path.GetExtension(model.ProfileImage.FileName).ToLowerInvariant();
                var allowedImgExts = new HashSet<string> { ".jpg", ".jpeg", ".png", ".webp" };
                if (!allowedImgExts.Contains(imgExt))
                {
                    throw new InvalidOperationException("Profile photo must be a JPG, PNG, or WEBP image.");
                }

                var imagesDir = Path.Combine(webRootPath, "images");
                Directory.CreateDirectory(imagesDir);
                var imgFileName = $"profile_{DateTime.UtcNow:yyyyMMddHHmmss}{imgExt}";
                var imgFullPath = Path.Combine(imagesDir, imgFileName);

                await using (var stream = new FileStream(imgFullPath, FileMode.Create))
                {
                    await model.ProfileImage.CopyToAsync(stream);
                }

                profile.ProfileImagePath = $"/images/{imgFileName}";
            }
            else if (!string.IsNullOrWhiteSpace(model.ProfileImagePath))
            {
                profile.ProfileImagePath = model.ProfileImagePath.Trim();
            }

            await _context.SaveChangesAsync();
        }

        public Task<Experience?> GetExperienceByIdAsync(int id) =>
            _context.Experiences.FirstOrDefaultAsync(e => e.Id == id);

        public async Task CreateExperienceAsync(Experience experience)
        {
            if (experience.IsCurrent) experience.EndDate = null;
            await _context.Experiences.AddAsync(experience);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateExperienceAsync(Experience experience)
        {
            var existing = await _context.Experiences.FirstOrDefaultAsync(e => e.Id == experience.Id);
            if (existing == null) return false;

            existing.RoleTitle = experience.RoleTitle.Trim();
            existing.CompanyOrOrganization = experience.CompanyOrOrganization.Trim();
            existing.EmploymentType = experience.EmploymentType.Trim();
            existing.Location = string.IsNullOrWhiteSpace(experience.Location) ? null : experience.Location.Trim();
            existing.StartDate = experience.StartDate;
            existing.IsCurrent = experience.IsCurrent;
            existing.EndDate = experience.IsCurrent ? null : experience.EndDate;
            existing.Description = experience.Description.Trim();
            existing.TechStack = string.IsNullOrWhiteSpace(experience.TechStack) ? null : experience.TechStack.Trim();
            existing.DisplayOrder = experience.DisplayOrder;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteExperienceAsync(int id)
        {
            var existing = await _context.Experiences.FirstOrDefaultAsync(e => e.Id == id);
            if (existing == null) return false;
            _context.Experiences.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        public Task<Project?> GetProjectByIdAsync(int id) =>
            _context.Projects.FirstOrDefaultAsync(p => p.Id == id);

        public async Task CreateProjectAsync(Project project)
        {
            await _context.Projects.AddAsync(project);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateProjectAsync(Project project)
        {
            var existing = await _context.Projects.FirstOrDefaultAsync(p => p.Id == project.Id);
            if (existing == null) return false;

            existing.Title = project.Title.Trim();
            existing.ShortSummary = project.ShortSummary.Trim();
            existing.FullDescription = project.FullDescription.Trim();
            existing.TechStack = project.TechStack.Trim();
            existing.GitHubUrl = string.IsNullOrWhiteSpace(project.GitHubUrl) ? null : project.GitHubUrl.Trim();
            existing.LiveDemoUrl = string.IsNullOrWhiteSpace(project.LiveDemoUrl) ? null : project.LiveDemoUrl.Trim();
            existing.IsFeatured = project.IsFeatured;
            existing.DisplayOrder = project.DisplayOrder;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteProjectAsync(int id)
        {
            var existing = await _context.Projects.FirstOrDefaultAsync(p => p.Id == id);
            if (existing == null) return false;
            _context.Projects.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        public Task<Certificate?> GetCertificateByIdAsync(int id) =>
            _context.Certificates.FirstOrDefaultAsync(c => c.Id == id);

        public async Task CreateCertificateAsync(Certificate certificate)
        {
            await _context.Certificates.AddAsync(certificate);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateCertificateAsync(Certificate certificate)
        {
            var existing = await _context.Certificates.FirstOrDefaultAsync(c => c.Id == certificate.Id);
            if (existing == null) return false;

            existing.Title = certificate.Title.Trim();
            existing.IssuingOrganization = certificate.IssuingOrganization.Trim();
            existing.IssueDate = certificate.IssueDate;
            existing.Category = string.IsNullOrWhiteSpace(certificate.Category) ? "General" : certificate.Category.Trim();
            existing.CredentialUrl = string.IsNullOrWhiteSpace(certificate.CredentialUrl) ? null : certificate.CredentialUrl.Trim();
            existing.DisplayOrder = certificate.DisplayOrder;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteCertificateAsync(int id)
        {
            var existing = await _context.Certificates.FirstOrDefaultAsync(c => c.Id == id);
            if (existing == null) return false;
            _context.Certificates.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        public Task<Course?> GetCourseByIdAsync(int id) =>
            _context.Courses.FirstOrDefaultAsync(c => c.Id == id);

        public async Task CreateCourseAsync(Course course)
        {
            await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateCourseAsync(Course course)
        {
            var existing = await _context.Courses.FirstOrDefaultAsync(c => c.Id == course.Id);
            if (existing == null) return false;

            existing.Title = course.Title.Trim();
            existing.PlatformOrInstitution = course.PlatformOrInstitution.Trim();
            existing.FocusArea = course.FocusArea.Trim();
            existing.CompletionDate = course.CompletionDate;
            existing.CertificateUrl = string.IsNullOrWhiteSpace(course.CertificateUrl) ? null : course.CertificateUrl.Trim();
            existing.DisplayOrder = course.DisplayOrder;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteCourseAsync(int id)
        {
            var existing = await _context.Courses.FirstOrDefaultAsync(c => c.Id == id);
            if (existing == null) return false;
            _context.Courses.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        public Task<Skill?> GetSkillByIdAsync(int id) =>
            _context.Skills.FirstOrDefaultAsync(s => s.Id == id);

        public async Task CreateSkillAsync(Skill skill)
        {
            await _context.Skills.AddAsync(skill);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateSkillAsync(Skill skill)
        {
            var existing = await _context.Skills.FirstOrDefaultAsync(s => s.Id == skill.Id);
            if (existing == null) return false;

            existing.Category = skill.Category.Trim();
            existing.Name = skill.Name.Trim();

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteSkillAsync(int id)
        {
            var existing = await _context.Skills.FirstOrDefaultAsync(s => s.Id == id);
            if (existing == null) return false;
            _context.Skills.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteContactMessageAsync(int id)
        {
            var existing = await _context.ContactMessages.FirstOrDefaultAsync(m => m.Id == id);
            if (existing == null) return false;
            _context.ContactMessages.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
