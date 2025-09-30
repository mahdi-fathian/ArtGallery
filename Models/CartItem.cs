using System.ComponentModel.DataAnnotations;

namespace ArtGalleryApi.Models
{
    public class CartItem
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ArtworkId { get; set; }
        public int Quantity { get; set; } = 1;
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual User User { get; set; } = null!;
        public virtual Artwork Artwork { get; set; } = null!;
    }
}