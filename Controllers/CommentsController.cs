using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ArtGalleryApi.Data;
using ArtGalleryApi.Models;

namespace ArtGalleryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CommentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("artwork/{artworkId}")]
        [AllowAnonymous]
        public IActionResult GetComments(int artworkId)
        {
            var comments = _context.Comments
                .Where(c => c.ArtworkId == artworkId && c.IsApproved)
                .OrderBy(c => c.CreatedAt)
                .ToList();
            return Ok(comments);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateComment([FromBody] CreateCommentRequest request)
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value);
            var comment = new Comment
            {
                Content = request.Content,
                UserId = userId,
                ArtworkId = request.ArtworkId,
                ParentCommentId = request.ParentCommentId
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetComments), new { artworkId = request.ArtworkId }, comment);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateComment(int id, [FromBody] UpdateCommentRequest request)
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value);
            var comment = _context.Comments.Find(id);
            if (comment == null || comment.UserId != userId) return NotFound();

            comment.Content = request.Content ?? comment.Content;
            comment.UpdatedAt = DateTime.UtcNow;
            comment.IsEdited = true;

            await _context.SaveChangesAsync();
            return Ok(comment);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteComment(int id)
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value);
            var comment = _context.Comments.Find(id);
            if (comment == null || comment.UserId != userId) return NotFound();

            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();
            return Ok("Comment deleted");
        }
    }

    public class CreateCommentRequest
    {
        public string Content { get; set; } = string.Empty;
        public int ArtworkId { get; set; }
        public int? ParentCommentId { get; set; }
    }

    public class UpdateCommentRequest
    {
        public string? Content { get; set; }
    }
}