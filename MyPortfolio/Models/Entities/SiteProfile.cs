using System.ComponentModel.DataAnnotations;

namespace MyPortfolio.Models.Entities
{
    public class SiteProfile
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string BadgeText { get; set; } = string.Empty;

        [Required, StringLength(120)]
        public string FullName { get; set; } = string.Empty;

        [Required, StringLength(250)]
        public string Headline { get; set; } = string.Empty;

        [Required]
        public string Bio { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Phone { get; set; }

        [StringLength(250)]
        public string? GitHubUrl { get; set; }

        [StringLength(250)]
        public string? LinkedInUrl { get; set; }

        [StringLength(120)]
        public string? Location { get; set; }

        [Required, StringLength(300)]
        public string CvFilePath { get; set; } = "/files/Nimshan_Tharamasinghe_CV.pdf";

        [StringLength(300)]
        public string? ProfileImagePath { get; set; }
    }
}
