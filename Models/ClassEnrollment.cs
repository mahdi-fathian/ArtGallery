using System.ComponentModel.DataAnnotations;

namespace ArtGalleryApi.Models
{
    public class ClassEnrollment
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int EducationClassId { get; set; }
        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual User User { get; set; } = null!;
        public virtual EducationClass EducationClass { get; set; } = null!;
    }
}