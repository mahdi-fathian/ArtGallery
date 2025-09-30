using System.ComponentModel.DataAnnotations;

namespace ArtGalleryApi.Models
{
    public class Follow
    {
        public int Id { get; set; }
        public int FollowerId { get; set; } // User who is following
        public int FollowingId { get; set; } // User being followed
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual User Follower { get; set; } = null!;
        public virtual User Following { get; set; } = null!;
    }
}