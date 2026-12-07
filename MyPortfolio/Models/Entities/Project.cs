using System.ComponentModel.DataAnnotations;

namespace MyPortfolio.Models.Entities
{
    public class Project
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(350)]
        public string ShortSummary { get; set; } = string.Empty;

        [Required]
        public string FullDescription { get; set; } = string.Empty;

        [Required]
        public string TechStack { get; set; } = string.Empty;

        public string? GitHubUrl { get; set; }
        public string? LiveDemoUrl { get; set; }
        public bool IsFeatured { get; set; }
        public int DisplayOrder { get; set; }
    }
}