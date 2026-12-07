using System.ComponentModel.DataAnnotations;

namespace MyPortfolio.Models.Entities
{
    public class Course
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(120)]
        public string PlatformOrInstitution { get; set; } = string.Empty; // e.g., Coursera, DeepLearning.AI, University

        [Required, StringLength(100)]
        public string FocusArea { get; set; } = string.Empty; // e.g., Machine Learning, DevOps, Networks

        public DateTime CompletionDate { get; set; }

        public string? CertificateUrl { get; set; }

        public int DisplayOrder { get; set; }
    }
}