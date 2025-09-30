using System.ComponentModel.DataAnnotations;

namespace ArtGalleryApi.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ArtworkId { get; set; }
        public int Quantity { get; set; } = 1;
        public decimal Price { get; set; } // Price at time of order

        // Navigation properties
        public virtual Order Order { get; set; } = null!;
        public virtual Artwork Artwork { get; set; } = null!;
    }
}