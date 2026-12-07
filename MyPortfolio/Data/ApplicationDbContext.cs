using Microsoft.EntityFrameworkCore;
using MyPortfolio.Models.Entities;

namespace MyPortfolio.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Project> Projects => Set<Project>();
        public DbSet<Skill> Skills => Set<Skill>();
        public DbSet<Certificate> Certificates => Set<Certificate>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Experience> Experiences => Set<Experience>();
        public DbSet<SiteProfile> SiteProfiles => Set<SiteProfile>();
        public DbSet<AdminUser> AdminUsers => Set<AdminUser>();
        public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    }
}