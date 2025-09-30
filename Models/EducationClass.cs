using System.ComponentModel.DataAnnotations;

namespace ArtGalleryApi.Models
{
    public class EducationClass
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Instructor { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Price { get; set; }
        public int MaxStudents { get; set; }
        public string? ImagePath { get; set; }

        // Navigation properties
        public virtual ICollection<ClassEnrollment> Enrollments { get; set; } = new List<ClassEnrollment>();
    }
}