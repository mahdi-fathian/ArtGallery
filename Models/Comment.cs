using System.ComponentModel.DataAnnotations;

namespace ArtGalleryApi.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public int UserId { get; set; }
        public int ArtworkId { get; set; }
        public int? ParentCommentId { get; set; } // For replies
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsApproved { get; set; } = false; // Moderation before posting
        public bool IsEdited { get; set; } = false;

        // Navigation properties
        public virtual User User { get; set; } = null!;
        public virtual Artwork Artwork { get; set; } = null!;
        public virtual Comment? ParentComment { get; set; }
        public virtual ICollection<Comment> Replies { get; set; } = new List<Comment>();
    }
}
