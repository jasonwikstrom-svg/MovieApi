using Microsoft.EntityFrameworkCore;
using MoviesApi.Data.Entities;

namespace MoviesApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<MovieEntity> Movies => Set<MovieEntity>();
    public DbSet<DirectorEntity> Directors => Set<DirectorEntity>();
    public DbSet<ReviewEntity> Reviews => Set<ReviewEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DirectorEntity>()
            .HasMany(d => d.Movies)
            .WithOne(m => m.Director)
            .HasForeignKey(m => m.DirectorId)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<MovieEntity>()
            .HasMany(m => m.Reviews)
            .WithOne(r => r.Movie)
            .HasForeignKey(r => r.MovieId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DirectorEntity>().HasData(
            new DirectorEntity
            {
                Id = 1,
                Name = "Christopher Nolan",
                BirthYear = 1970,
                Nationality = "British-American"
            },
            new DirectorEntity
            {
                Id = 2,
                Name = "Quentin Tarantino",
                BirthYear = 1963,
                Nationality = "American"
            },
            new DirectorEntity
            {
                Id = 3,
                Name = "Greta Gerwig",
                BirthYear = 1983,
                Nationality = "American"
            }
        );

        modelBuilder.Entity<MovieEntity>().HasData(
            new MovieEntity
            {
                Id = 1,
                Title = "Inception",
                ReleaseYear = 2010,
                Genre = "Sci-Fi",
                DurationMinutes = 148,
                DirectorId = 1
            },
            new MovieEntity
            {
                Id = 2,
                Title = "Interstellar",
                ReleaseYear = 2014,
                Genre = "Sci-Fi",
                DurationMinutes = 169,
                DirectorId = 1
            },
            new MovieEntity
            {
                Id = 3,
                Title = "Pulp Fiction",
                ReleaseYear = 1994,
                Genre = "Crime",
                DurationMinutes = 154,
                DirectorId = 2
            },
            new MovieEntity
            {
                Id = 4,
                Title = "Barbie",
                ReleaseYear = 2023,
                Genre = "Comedy",
                DurationMinutes = 114,
                DirectorId = 3
            }
        );

        modelBuilder.Entity<ReviewEntity>().HasData(
            new ReviewEntity
            {
                Id = 1,
                ReviewerName = "Alice",
                Rating = 5,
                Comment = "Amazing movie!",
                MovieId = 1
            },
            new ReviewEntity
            {
                Id = 2,
                ReviewerName = "Bob",
                Rating = 4,
                Comment = "Great visuals and story.",
                MovieId = 2
            },
            new ReviewEntity
            {
                Id = 3,
                ReviewerName = "Charlie",
                Rating = 5,
                Comment = "Classic movie!",
                MovieId = 3
            },
            new ReviewEntity
            {
                Id = 4,
                ReviewerName = "Diana",
                Rating = 4,
                Comment = "Fantastic movie!",
                MovieId = 4
            }
        );
        
        base.OnModelCreating(modelBuilder);
    }
}