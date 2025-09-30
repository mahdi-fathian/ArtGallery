using System.ComponentModel.DataAnnotations;

namespace ArtGalleryApi.Models
{
    public class Favorite
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ArtworkId { get; set; }
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual User User { get; set; } = null!;
        public virtual Artwork Artwork { get; set; } = null!;
    }
}