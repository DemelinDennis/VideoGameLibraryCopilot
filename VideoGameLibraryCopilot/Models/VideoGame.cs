using System.ComponentModel.DataAnnotations;

namespace VideoGameLibraryCopilot.Models
{
    public class VideoGame
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        public Company? Developer { get; set; }

        public Company? Publisher { get; set; }

        public DateOnly? ReleaseDate { get; set; }

        public Platform Platform { get; set; } = Platform.Unknown;

        public Genre Genre { get; set; } = Genre.Unknown;

        [Range(0, double.MaxValue)]
        public decimal? Price { get; set; }

        public List<Review> Reviews { get; set; } = new();

        public double AverageScore => Reviews.Any() ? Reviews.Average(r => r.Score) : 0;

        public int ReviewCount => Reviews.Count;
    }
}
