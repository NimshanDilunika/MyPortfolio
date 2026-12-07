using System;
using System.ComponentModel.DataAnnotations;

namespace MyPortfolio.Models.Entities
{
    public class Experience
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string RoleTitle { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string CompanyOrOrganization { get; set; } = string.Empty;

        [Required, StringLength(60)]
        public string EmploymentType { get; set; } = "Full-Time";

        [StringLength(120)]
        public string? Location { get; set; }

        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        public bool IsCurrent { get; set; }

        [Required]
        public string Description { get; set; } = string.Empty;

        [StringLength(400)]
        public string? TechStack { get; set; }

        public int DisplayOrder { get; set; }
    }
}
