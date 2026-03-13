using System.ComponentModel.DataAnnotations;

namespace VideoGameLibraryCopilot.Models
{
    public class Review
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Range(1, 10)]
        public int Score { get; set; }

        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string? Reviewer { get; set; }
    }
}
