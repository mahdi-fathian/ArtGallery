using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ArtGalleryApi.Data;
using ArtGalleryApi.Models;

namespace ArtGalleryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ArtworksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ArtworksController(ApplicationDbContext context)
        {
            _context = context;
        }

[HttpGet]
[AllowAnonymous]
public IActionResult GetArtworks([FromQuery] string? style, [FromQuery] string? type, [FromQuery] string? color, [FromQuery] string? region, [FromQuery] string? artist, [FromQuery] int page = 1, [FromQuery] int size = 10)
{
    var query = _context.Artworks.Where(a => a.IsApproved).AsQueryable();

    if (!string.IsNullOrEmpty(style)) query = query.Where(a => a.Style.Contains(style));
    if (!string.IsNullOrEmpty(type)) query = query.Where(a => a.PaintType.Contains(type));
    if (!string.IsNullOrEmpty(color)) query = query.Where(a => a.ColorTheme.Contains(color));
    if (!string.IsNullOrEmpty(region)) query = query.Where(a => a.Region.Contains(region));
    if (!string.IsNullOrEmpty(artist)) query = query.Where(a => a.User.Username.Contains(artist));

    var total = query.Count();
    var items = query.Skip((page - 1) * size).Take(size).ToList();
    return Ok(new { Items = items, Total = total, Page = page, Size = size });
}

        [HttpGet("{id}")]
        [AllowAnonymous]
        public IActionResult GetArtwork(int id)
        {
            var artwork = _context.Artworks.Find(id);
            if (artwork == null) return NotFound();
            return Ok(artwork);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateArtwork([FromBody] CreateArtworkRequest request)
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value);
            var artwork = new Artwork
            {
                Title = request.Title,
                Description = request.Description,
                Style = request.Style,
                PaintType = request.PaintType,
                ColorTheme = request.ColorTheme,
                Region = request.Region,
                Price = request.Price,
                ImagePath = request.ImagePath,
                UserId = userId,
                CategoryId = request.CategoryId
            };

            _context.Artworks.Add(artwork);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetArtwork), new { id = artwork.Id }, artwork);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateArtwork(int id, [FromBody] UpdateArtworkRequest request)
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value);
            var artwork = _context.Artworks.Find(id);
            if (artwork == null || artwork.UserId != userId) return NotFound();

            artwork.Title = request.Title ?? artwork.Title;
            artwork.Description = request.Description ?? artwork.Description;
            artwork.Style = request.Style ?? artwork.Style;
            artwork.PaintType = request.PaintType ?? artwork.PaintType;
            artwork.ColorTheme = request.ColorTheme ?? artwork.ColorTheme;
            artwork.Region = request.Region ?? artwork.Region;
            artwork.Price = request.Price ?? artwork.Price;
            artwork.ImagePath = request.ImagePath ?? artwork.ImagePath;
            artwork.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(artwork);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteArtwork(int id)
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value);
            var artwork = _context.Artworks.Find(id);
            if (artwork == null || artwork.UserId != userId) return NotFound();

            artwork.IsDeleted = true;
            await _context.SaveChangesAsync();
            return Ok("Artwork deleted");
        }

        [HttpPost("{id}/like")]
        [Authorize]
        public async Task<IActionResult> LikeArtwork(int id)
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value);
            if (_context.Likes.Any(l => l.UserId == userId && l.ArtworkId == id))
                return BadRequest("Already liked");

            var like = new Like { UserId = userId, ArtworkId = id };
            _context.Likes.Add(like);
            await _context.SaveChangesAsync();
            return Ok("Liked");
        }

        [HttpDelete("{id}/like")]
        [Authorize]
        public async Task<IActionResult> UnlikeArtwork(int id)
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value);
            var like = _context.Likes.FirstOrDefault(l => l.UserId == userId && l.ArtworkId == id);
            if (like == null) return NotFound();

            _context.Likes.Remove(like);
            await _context.SaveChangesAsync();
            return Ok("Unliked");
        }

        [HttpPost("{id}/favorite")]
        [Authorize]
        public async Task<IActionResult> AddToFavorites(int id)
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value);
            if (_context.Favorites.Any(f => f.UserId == userId && f.ArtworkId == id))
                return BadRequest("Already in favorites");

            var favorite = new Favorite { UserId = userId, ArtworkId = id };
            _context.Favorites.Add(favorite);
            await _context.SaveChangesAsync();
            return Ok("Added to favorites");
        }

        [HttpDelete("{id}/favorite")]
        [Authorize]
        public async Task<IActionResult> RemoveFromFavorites(int id)
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value);
            var favorite = _context.Favorites.FirstOrDefault(f => f.UserId == userId && f.ArtworkId == id);
            if (favorite == null) return NotFound();

            _context.Favorites.Remove(favorite);
            await _context.SaveChangesAsync();
            return Ok("Removed from favorites");
        }
    }

    public class CreateArtworkRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Style { get; set; } = string.Empty;
        public string PaintType { get; set; } = string.Empty;
        public string? ColorTheme { get; set; }
        public string? Region { get; set; }
        public decimal Price { get; set; }
        public string ImagePath { get; set; } = string.Empty;
        public int? CategoryId { get; set; }
    }

    public class UpdateArtworkRequest
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Style { get; set; }
        public string? PaintType { get; set; }
        public string? ColorTheme { get; set; }
        public string? Region { get; set; }
        public decimal? Price { get; set; }
        public string? ImagePath { get; set; }
    }
}
