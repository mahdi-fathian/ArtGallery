using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ArtGalleryApi.Data;
using ArtGalleryApi.Models;

namespace ArtGalleryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FollowsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FollowsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("follow/{userId}")]
        public async Task<IActionResult> FollowUser(int userId)
        {
            var currentUserId = int.Parse(User.FindFirst("sub")?.Value);
            if (currentUserId == userId) return BadRequest("Cannot follow yourself");

            var userToFollow = _context.Users.Find(userId);
            if (userToFollow == null) return NotFound("User not found");

            var existingFollow = _context.Follows.FirstOrDefault(f => f.FollowerId == currentUserId && f.FollowingId == userId);
            if (existingFollow != null) return BadRequest("Already following");

            var follow = new Follow
            {
                FollowerId = currentUserId,
                FollowingId = userId
            };

            _context.Follows.Add(follow);
            await _context.SaveChangesAsync();
            return Ok("Followed successfully");
        }

        [HttpDelete("unfollow/{userId}")]
        public async Task<IActionResult> UnfollowUser(int userId)
        {
            var currentUserId = int.Parse(User.FindFirst("sub")?.Value);
            var follow = _context.Follows.FirstOrDefault(f => f.FollowerId == currentUserId && f.FollowingId == userId);
            if (follow == null) return NotFound("Not following this user");

            _context.Follows.Remove(follow);
            await _context.SaveChangesAsync();
            return Ok("Unfollowed successfully");
        }

        [HttpGet("followers")]
        public IActionResult GetFollowers()
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value);
            var followers = _context.Follows
                .Where(f => f.FollowingId == userId)
                .Select(f => f.Follower)
                .ToList();
            return Ok(followers);
        }

        [HttpGet("following")]
        public IActionResult GetFollowing()
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value);
            var following = _context.Follows
                .Where(f => f.FollowerId == userId)
                .Select(f => f.Following)
                .ToList();
            return Ok(following);
        }
    }
}