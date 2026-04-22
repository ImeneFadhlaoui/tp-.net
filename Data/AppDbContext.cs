using Microsoft.EntityFrameworkCore;
using TP4.Models;

namespace TP4.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Movie> Movies { get; set; }
        public DbSet<Genre> Genres { get; set; }

        public void Seed()
        {
            // Seed Genres
            if (!Genres.Any())
            {
                Genres.AddRange(new List<Genre>
                {
                    new Genre { Name = "Action" },
                    new Genre { Name = "Comedy" },
                    new Genre { Name = "Drama" }
                });

                SaveChanges();
            }

            // Seed Movies
            if (!Movies.Any())
            {
                var genre = Genres.FirstOrDefault(g => g.Name == "Action");

                if (genre != null)
                {
                    Movies.Add(new Movie
                    {
                        Title = "Inception",
                        GenreId = genre.Id
                    });

                    SaveChanges();
                }
            }
        }
    }
}