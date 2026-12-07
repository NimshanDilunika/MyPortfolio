using System.ComponentModel.DataAnnotations;

namespace MyPortfolio.Models.Entities
{
    public class Skill
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Category { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

    }
}