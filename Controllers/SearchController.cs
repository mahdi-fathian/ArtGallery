using Microsoft.AspNetCore.Mvc;
using ArtGalleryApi.Data;
using ArtGalleryApi.Models;

namespace ArtGalleryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SearchController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("artworks")]
        public IActionResult SearchArtworks([FromQuery] string query)
        {
            if (string.IsNullOrEmpty(query)) return BadRequest("Query is required");

            var artworks = _context.Artworks
                .Where(a => a.IsApproved && !a.IsDeleted &&
                           (a.Title.Contains(query) ||
                            a.Description.Contains(query) ||
                            a.Style.Contains(query) ||
                            a.PaintType.Contains(query) ||
                            a.User.Username.Contains(query)))
                .ToList();
            return Ok(artworks);
        }

        [HttpGet("artists")]
        public IActionResult SearchArtists([FromQuery] string query)
        {
            if (string.IsNullOrEmpty(query)) return BadRequest("Query is required");

            var artists = _context.Users
                .Where(u => !u.IsDeleted &&
                           (u.Username.Contains(query) ||
                            u.Email.Contains(query) ||
                            u.Bio.Contains(query)))
                .ToList();
            return Ok(artists);
        }

        [HttpGet("blog")]
        public IActionResult SearchBlog([FromQuery] string query)
        {
            if (string.IsNullOrEmpty(query)) return BadRequest("Query is required");

            var posts = _context.BlogPosts
                .Where(b => b.IsPublished &&
                           (b.Title.Contains(query) ||
                            b.Content.Contains(query)))
                .ToList();
            return Ok(posts);
        }

        [HttpGet("google")]
        public IActionResult SearchGoogle([FromQuery] string query)
        {
            if (string.IsNullOrEmpty(query)) return BadRequest("Query is required");

            // Redirect to Google search
            var googleUrl = $"https://www.google.com/search?q={Uri.EscapeDataString(query)}";
            return Redirect(googleUrl);
        }
    }
}