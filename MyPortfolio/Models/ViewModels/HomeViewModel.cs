using MyPortfolio.Models.Entities;

namespace MyPortfolio.Models.ViewModels
{
    public class HomeViewModel
    {
        public SiteProfile Profile { get; set; } = new();
        public IEnumerable<Experience> Experiences { get; set; } = new List<Experience>();
        public IEnumerable<Project> Projects { get; set; } = new List<Project>();
        public ILookup<string, Skill> SkillsGrouped { get; set; } = Enumerable.Empty<Skill>().ToLookup(x => x.Category);
        public IEnumerable<Certificate> Certificates { get; set; } = new List<Certificate>();
        public IEnumerable<Course> Courses { get; set; } = new List<Course>();
    }
}