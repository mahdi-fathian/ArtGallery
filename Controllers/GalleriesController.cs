using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ArtGalleryApi.Data;
using ArtGalleryApi.Models;

namespace ArtGalleryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GalleriesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public GalleriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetGalleries()
        {
            var galleries = _context.Galleries.ToList();
            return Ok(galleries);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public IActionResult GetGallery(int id)
        {
            var gallery = _context.Galleries.Find(id);
            if (gallery == null) return NotFound();
            return Ok(gallery);
        }

        [HttpGet("{id}/artworks")]
        [AllowAnonymous]
        public IActionResult GetGalleryArtworks(int id)
        {
            var artworks = _context.Artworks
                .Where(a => a.GalleryId == id && a.IsApproved && !a.IsDeleted)
                .ToList();
            return Ok(artworks);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateGallery([FromBody] CreateGalleryRequest request)
        {
            var gallery = new Gallery
            {
                Name = request.Name,
                Description = request.Description,
                Location = request.Location,
                ImagePath = request.ImagePath
            };

            _context.Galleries.Add(gallery);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetGallery), new { id = gallery.Id }, gallery);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateGallery(int id, [FromBody] UpdateGalleryRequest request)
        {
            var gallery = _context.Galleries.Find(id);
            if (gallery == null) return NotFound();

            gallery.Name = request.Name ?? gallery.Name;
            gallery.Description = request.Description ?? gallery.Description;
            gallery.Location = request.Location ?? gallery.Location;
            gallery.ImagePath = request.ImagePath ?? gallery.ImagePath;

            await _context.SaveChangesAsync();
            return Ok(gallery);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteGallery(int id)
        {
            var gallery = _context.Galleries.Find(id);
            if (gallery == null) return NotFound();

            _context.Galleries.Remove(gallery);
            await _context.SaveChangesAsync();
            return Ok("Gallery deleted");
        }
    }

    public class CreateGalleryRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Location { get; set; }
        public string? ImagePath { get; set; }
    }

    public class UpdateGalleryRequest
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Location { get; set; }
        public string? ImagePath { get; set; }
    }
}