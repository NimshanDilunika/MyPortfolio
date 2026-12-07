using System;
using System.ComponentModel.DataAnnotations;

namespace MyPortfolio.Models.Entities
{
    public class AdminUser
    {
        public int Id { get; set; }

        [Required, StringLength(80)]
        public string Username { get; set; } = string.Empty;

        [Required, StringLength(300)]
        public string PasswordHash { get; set; } = string.Empty;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
