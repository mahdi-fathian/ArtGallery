using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ArtGalleryApi.Data;
using ArtGalleryApi.Models;

namespace ArtGalleryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PainterOfTheMonthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PainterOfTheMonthController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetPainterOfTheMonth()
        {
            // Simple logic: user with most likes on artworks in the last month
            var lastMonth = DateTime.UtcNow.AddMonths(-1);
            var painter = _context.Users
                .Where(u => !u.IsDeleted)
                .Select(u => new
                {
                    User = u,
                    LikeCount = u.Artworks.Sum(a => a.Likes.Count(l => l.CreatedAt >= lastMonth))
                })
                .OrderByDescending(x => x.LikeCount)
                .FirstOrDefault();

            if (painter == null) return NotFound("No painter found");

            return Ok(new
            {
                Painter = painter.User,
                LikeCount = painter.LikeCount,
                Artworks = painter.User.Artworks.Where(a => a.CreatedAt >= lastMonth).ToList()
            });
        }
    }
}