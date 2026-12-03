using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoviesApi.Domain.Movies;

namespace MoviesApi.Infrastructure.Persistence.Configurations;

public class MovieConfiguration : IEntityTypeConfiguration<Movie>
{
    public void Configure(EntityTypeBuilder<Movie> builder)
    {
        builder.ToTable("Movies");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(m => m.PosterPath)
            .HasMaxLength(200);

        builder.Property(m => m.ScriptPath)
            .HasMaxLength(200);

        builder.HasOne(m => m.Genre)
            .WithMany(g => g.Movies)
            .HasForeignKey(m => m.GenreId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Movie { Id = 1, Title = "Inception", ReleaseYear = 2010, GenreId = 1 },
            new Movie { Id = 2, Title = "The Dark Knight", ReleaseYear = 2008, GenreId = 2},
            new Movie { Id = 3, Title = "Interstellar", ReleaseYear = 2014, GenreId = 1},
            new Movie { Id = 4, Title = "Parasite", ReleaseYear = 2019, GenreId = 3},
            new Movie { Id = 5, Title = "The Shawshank Redemption", ReleaseYear = 1994, GenreId = 4});
        }
} 