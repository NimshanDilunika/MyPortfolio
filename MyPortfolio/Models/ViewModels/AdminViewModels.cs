using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using MyPortfolio.Models.Entities;

namespace MyPortfolio.Models.ViewModels
{
    public class AdminLoginViewModel
    {
        [Required(ErrorMessage = "Username is required.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public string? ReturnUrl { get; set; }
    }

    public class SiteProfileEditViewModel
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

        [StringLength(300)]
        public string CvFilePath { get; set; } = "/files/Nimshan_Tharamasinghe_CV.pdf";

        public IFormFile? CvFile { get; set; }

        [StringLength(300)]
        public string? ProfileImagePath { get; set; }

        public IFormFile? ProfileImage { get; set; }

        public bool RemoveProfileImage { get; set; }
    }

    public class ChangePasswordViewModel
    {
        [Required, DataType(DataType.Password)]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required, MinLength(6, ErrorMessage = "New password must be at least 6 characters."), DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        [Required, Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match."), DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class AdminDashboardViewModel
    {
        public string ActiveTab { get; set; } = "experiences";
        public SiteProfileEditViewModel Profile { get; set; } = new();
        public IEnumerable<Experience> Experiences { get; set; } = new List<Experience>();
        public IEnumerable<Project> Projects { get; set; } = new List<Project>();
        public IEnumerable<Certificate> Certificates { get; set; } = new List<Certificate>();
        public IEnumerable<Course> Courses { get; set; } = new List<Course>();
        public IEnumerable<Skill> Skills { get; set; } = new List<Skill>();
        public IEnumerable<ContactMessage> Messages { get; set; } = new List<ContactMessage>();
        public string AdminUsername { get; set; } = "admin";
    }
}
