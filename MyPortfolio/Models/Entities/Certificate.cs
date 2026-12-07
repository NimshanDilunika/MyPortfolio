using System;
using System.ComponentModel.DataAnnotations;

namespace MyPortfolio.Models.Entities
{
    public class Certificate
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string IssuingOrganization { get; set; } = string.Empty;

        public DateTime IssueDate { get; set; }

        public string? CredentialUrl { get; set; }

        public string Category { get; set; } = "General";

        public int DisplayOrder { get; set; }
    }
}