using Microsoft.AspNetCore.Mvc;
using VideoGameLibraryCopilot.Models;

namespace VideoGameLibraryCopilot.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VideoGamesController : ControllerBase
    {
        private static readonly object _lock = new();

        private static readonly List<VideoGame> _games = new()
        {
            new VideoGame
            {
                Title = "Space Adventure",
                Description = "A sci-fi action-adventure across the galaxy.",
                Developer = new Company { Name = "Nebula Studios", Country = "USA", Founded = DateOnly.FromDateTime(new DateTime(2010,1,1)) },
                Publisher = new Company { Name = "Orbit Games", Country = "UK", Founded = DateOnly.FromDateTime(new DateTime(2012,5,10)) },
                ReleaseDate = DateOnly.FromDateTime(new DateTime(2022,11,15)),
                Platform = Platform.PC,
                Genre = Genre.Adventure,
                Price = 39.99m,
                Reviews = new List<Review>
                {
                    new Review { Score = 8, Comment = "Great visuals!", Reviewer = "Alice" },
                    new Review { Score = 7, Comment = "Solid gameplay", Reviewer = "Bob" }
                }
            },
            new VideoGame
            {
                Title = "Racing Pro X",
                Description = "High octane racing experience.",
                Developer = new Company { Name = "SpeedWorks", Country = "Germany", Founded = DateOnly.FromDateTime(new DateTime(2005,3,20)) },
                Publisher = new Company { Name = "TrackPublish", Country = "Germany" },
                ReleaseDate = DateOnly.FromDateTime(new DateTime(2021,6,1)),
                Platform = Platform.PlayStation,
                Genre = Genre.Racing,
                Price = 59.99m,
                Reviews = new List<Review>
                {
                    new Review { Score = 9, Comment = "Best racing physics", Reviewer = "Carlos" }
                }
            }
        };

        [HttpGet]
        public ActionResult<IEnumerable<VideoGame>> GetAll()
        {
            return Ok(_games);
        }

        [HttpGet("{id}", Name = "GetVideoGame")]
        public ActionResult<VideoGame> GetById(Guid id)
        {
            var game = _games.FirstOrDefault(g => g.Id == id);
            if (game == null) return NotFound();
            return Ok(game);
        }

        [HttpPost]
        public ActionResult<VideoGame> Create([FromBody] VideoGame model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            lock (_lock)
            {
                model.Id = Guid.NewGuid();
                model.Reviews ??= new List<Review>();
                _games.Add(model);
            }

            return CreatedAtRoute("GetVideoGame", new { id = model.Id }, model);
        }

        [HttpPut("{id}")]
        public IActionResult Update(Guid id, [FromBody] VideoGame model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (model == null) return BadRequest();
            if (model.Id != Guid.Empty && model.Id != id) return BadRequest("Id in body must match route id.");

            lock (_lock)
            {
                var existing = _games.FirstOrDefault(g => g.Id == id);
                if (existing == null) return NotFound();

                // update fields
                existing.Title = model.Title;
                existing.Description = model.Description;
                existing.Developer = model.Developer;
                existing.Publisher = model.Publisher;
                existing.ReleaseDate = model.ReleaseDate;
                existing.Platform = model.Platform;
                existing.Genre = model.Genre;
                existing.Price = model.Price;

                // Replace reviews if provided; otherwise keep existing
                if (model.Reviews != null && model.Reviews.Any())
                {
                    existing.Reviews = model.Reviews;
                }
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            lock (_lock)
            {
                var existing = _games.FirstOrDefault(g => g.Id == id);
                if (existing == null) return NotFound();
                _games.Remove(existing);
            }

            return NoContent();
        }
    }
}
