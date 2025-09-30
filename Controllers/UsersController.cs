using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ArtGalleryApi.Data;
using ArtGalleryApi.Models;
using BCrypt.Net;

namespace ArtGalleryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("profile")]
        public IActionResult GetProfile()
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value);
            var user = _context.Users.Find(userId);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value);
            var user = _context.Users.Find(userId);
            if (user == null) return NotFound();

            user.Username = request.Username ?? user.Username;
            user.Email = request.Email ?? user.Email;
            user.Bio = request.Bio ?? user.Bio;
            user.ProfileImage = request.ProfileImage ?? user.ProfileImage;
            user.UpdatedAt = DateTime.UtcNow;

            if (!string.IsNullOrEmpty(request.Password))
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            await _context.SaveChangesAsync();
            return Ok(user);
        }

        [HttpDelete("account")]
        public async Task<IActionResult> DeleteAccount()
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value);
            var user = _context.Users.Find(userId);
            if (user == null) return NotFound();

            user.IsDeleted = true;
            user.IsActive = false;
            await _context.SaveChangesAsync();
            return Ok("Account deleted");
        }

        [HttpGet("artists")]
        [AllowAnonymous]
        public IActionResult GetArtists()
        {
            var artists = _context.Users.Where(u => u.Artworks.Any()).ToList();
            return Ok(artists);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public IActionResult GetUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound();
            return Ok(user);
        }
    }

    public class UpdateProfileRequest
    {
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? Bio { get; set; }
        public string? ProfileImage { get; set; }
    }
}