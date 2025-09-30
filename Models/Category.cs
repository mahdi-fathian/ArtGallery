using System.ComponentModel.DataAnnotations;

namespace ArtGalleryApi.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // e.g., Painting, Sculpture
        public string Description { get; set; } = string.Empty;

        // Navigation properties
        public virtual ICollection<Artwork> Artworks { get; set; } = new List<Artwork>();
    }
}
