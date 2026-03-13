using System.ComponentModel.DataAnnotations;

namespace VideoGameLibraryCopilot.Models
{
    public class Company
    {
        [Required]
        public string Name { get; set; } = null!;

        public string? Country { get; set; }

        public DateOnly? Founded { get; set; }
    }
}
