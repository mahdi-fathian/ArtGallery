using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ArtGalleryApi.Data;
using ArtGalleryApi.Models;

namespace ArtGalleryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EducationController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EducationController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("classes")]
        [AllowAnonymous]
        public IActionResult GetClasses()
        {
            var classes = _context.EducationClasses.ToList();
            return Ok(classes);
        }

        [HttpGet("classes/{id}")]
        [AllowAnonymous]
        public IActionResult GetClass(int id)
        {
            var educationClass = _context.EducationClasses.Find(id);
            if (educationClass == null) return NotFound();
            return Ok(educationClass);
        }

        [HttpPost("classes/{id}/enroll")]
        [Authorize]
        public async Task<IActionResult> EnrollInClass(int id)
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value);
            var educationClass = _context.EducationClasses.Find(id);
            if (educationClass == null) return NotFound("Class not found");

            var existingEnrollment = _context.ClassEnrollments.FirstOrDefault(e => e.UserId == userId && e.EducationClassId == id);
            if (existingEnrollment != null) return BadRequest("Already enrolled");

            var enrollment = new ClassEnrollment
            {
                UserId = userId,
                EducationClassId = id
            };

            _context.ClassEnrollments.Add(enrollment);
            await _context.SaveChangesAsync();
            return Ok("Enrolled successfully");
        }

        [HttpGet("my-classes")]
        [Authorize]
        public IActionResult GetMyClasses()
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value);
            var enrollments = _context.ClassEnrollments
                .Where(e => e.UserId == userId)
                .Select(e => e.EducationClass)
                .ToList();
            return Ok(enrollments);
        }

        [HttpPost("classes")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateClass([FromBody] CreateClassRequest request)
        {
            var educationClass = new EducationClass
            {
                Title = request.Title,
                Description = request.Description,
                Instructor = request.Instructor,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Price = request.Price,
                MaxStudents = request.MaxStudents,
                ImagePath = request.ImagePath
            };

            _context.EducationClasses.Add(educationClass);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetClass), new { id = educationClass.Id }, educationClass);
        }

        [HttpPut("classes/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateClass(int id, [FromBody] UpdateClassRequest request)
        {
            var educationClass = _context.EducationClasses.Find(id);
            if (educationClass == null) return NotFound();

            educationClass.Title = request.Title ?? educationClass.Title;
            educationClass.Description = request.Description ?? educationClass.Description;
            educationClass.Instructor = request.Instructor ?? educationClass.Instructor;
            educationClass.StartDate = request.StartDate ?? educationClass.StartDate;
            educationClass.EndDate = request.EndDate ?? educationClass.EndDate;
            educationClass.Price = request.Price ?? educationClass.Price;
            educationClass.MaxStudents = request.MaxStudents ?? educationClass.MaxStudents;
            educationClass.ImagePath = request.ImagePath ?? educationClass.ImagePath;

            await _context.SaveChangesAsync();
            return Ok(educationClass);
        }

        [HttpDelete("classes/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteClass(int id)
        {
            var educationClass = _context.EducationClasses.Find(id);
            if (educationClass == null) return NotFound();

            _context.EducationClasses.Remove(educationClass);
            await _context.SaveChangesAsync();
            return Ok("Class deleted");
        }
    }

    public class CreateClassRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Instructor { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Price { get; set; }
        public int MaxStudents { get; set; }
        public string? ImagePath { get; set; }
    }

    public class UpdateClassRequest
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Instructor { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? Price { get; set; }
        public int? MaxStudents { get; set; }
        public string? ImagePath { get; set; }
    }
}