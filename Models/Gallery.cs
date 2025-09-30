using System.ComponentModel.DataAnnotations;

namespace ArtGalleryApi.Models
{
    public class Gallery
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Location { get; set; } // Address or coordinates
        public string? ImagePath { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<Artwork> Artworks { get; set; } = new List<Artwork>();
    }
}