using System.ComponentModel.DataAnnotations;

namespace ArtGalleryApi.Models
{
    public class Artwork
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty; // Specific description including style and features
        public string Style { get; set; } = string.Empty; // e.g., Impressionism, Realism, Abstraction
        public string PaintType { get; set; } = string.Empty; // e.g., Oil Painting, Watercolor
        public string? ColorTheme { get; set; } // Dominant color for filtering
        public string? Region { get; set; } // Geographic region of artist
        public decimal Price { get; set; }
        public string ImagePath { get; set; } = string.Empty; // Path to uploaded image
        public int UserId { get; set; } // Uploader/Artist
        public int? CategoryId { get; set; } // Optional category
        public int? GalleryId { get; set; } // Optional gallery
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsApproved { get; set; } = false; // Admin moderation
        public bool IsDeleted { get; set; } = false;

        // Navigation properties
        public virtual User User { get; set; } = null!;
        public virtual Category? Category { get; set; }
        public virtual Gallery? Gallery { get; set; }
        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public virtual ICollection<Like> Likes { get; set; } = new List<Like>();
        public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
        public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}
