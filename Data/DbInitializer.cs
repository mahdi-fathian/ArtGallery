using ArtGalleryApi.Models;
using BCrypt.Net;

namespace ArtGalleryApi.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Users.Any()) return; // DB has been seeded

            // Seed Categories
            var categories = new Category[]
            {
                new Category { Name = "Painting", Description = "Traditional paintings" },
                new Category { Name = "Sculpture", Description = "3D art pieces" },
                new Category { Name = "Digital Art", Description = "Computer-generated art" }
            };
            context.Categories.AddRange(categories);
            context.SaveChanges();

            // Seed Users
            var users = new User[]
            {
                new User { Username = "admin", Email = "admin@example.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"), Role = "Admin" },
                new User { Username = "artist1", Email = "artist1@example.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("pass123"), Role = "User" },
                new User { Username = "buyer1", Email = "buyer1@example.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("pass123"), Role = "User" }
            };
            context.Users.AddRange(users);
            context.SaveChanges();

            // Seed Artworks
            var artworks = new Artwork[]
            {
                new Artwork { Title = "Sunset Landscape", Description = "A beautiful sunset over mountains", Style = "Impressionism", PaintType = "Oil Painting", Price = 500, ImagePath = "/uploads/sample1.jpg", UserId = 2, CategoryId = 1, IsApproved = true },
                new Artwork { Title = "Abstract Sculpture", Description = "Modern abstract sculpture", Style = "Abstraction", PaintType = "Sculpture", Price = 800, ImagePath = "/uploads/sample2.jpg", UserId = 2, CategoryId = 2, IsApproved = true }
            };
            context.Artworks.AddRange(artworks);
            context.SaveChanges();

            // Seed Galleries
            var galleries = new Gallery[]
            {
                new Gallery { Name = "Modern Art Gallery", Description = "Showcasing modern artworks", Location = "Tehran, Iran" }
            };
            context.Galleries.AddRange(galleries);
            context.SaveChanges();
        }
    }
}