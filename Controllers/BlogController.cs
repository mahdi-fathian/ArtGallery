using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ArtGalleryApi.Data;
using ArtGalleryApi.Models;

namespace ArtGalleryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BlogController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BlogController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetBlogPosts()
        {
            var posts = _context.BlogPosts
                .Where(b => b.IsPublished)
                .OrderByDescending(b => b.PublishedAt)
                .ToList();
            return Ok(posts);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public IActionResult GetBlogPost(int id)
        {
            var post = _context.BlogPosts.Find(id);
            if (post == null || !post.IsPublished) return NotFound();
            return Ok(post);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateBlogPost([FromBody] CreateBlogPostRequest request)
        {
            var authorId = int.Parse(User.FindFirst("sub")?.Value);
            var post = new BlogPost
            {
                Title = request.Title,
                Content = request.Content,
                ImagePath = request.ImagePath,
                AuthorId = authorId,
                IsPublished = request.IsPublished
            };

            _context.BlogPosts.Add(post);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetBlogPost), new { id = post.Id }, post);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateBlogPost(int id, [FromBody] UpdateBlogPostRequest request)
        {
            var post = _context.BlogPosts.Find(id);
            if (post == null) return NotFound();

            post.Title = request.Title ?? post.Title;
            post.Content = request.Content ?? post.Content;
            post.ImagePath = request.ImagePath ?? post.ImagePath;
            post.IsPublished = request.IsPublished ?? post.IsPublished;

            await _context.SaveChangesAsync();
            return Ok(post);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteBlogPost(int id)
        {
            var post = _context.BlogPosts.Find(id);
            if (post == null) return NotFound();

            _context.BlogPosts.Remove(post);
            await _context.SaveChangesAsync();
            return Ok("Blog post deleted");
        }
    }

    public class CreateBlogPostRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? ImagePath { get; set; }
        public bool IsPublished { get; set; } = false;
    }

    public class UpdateBlogPostRequest
    {
        public string? Title { get; set; }
        public string? Content { get; set; }
        public string? ImagePath { get; set; }
        public bool? IsPublished { get; set; }
    }
}