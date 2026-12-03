using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoviesApi.Domain.Genres;

namespace MoviesApi.Infrastructure.Persistence.Configurations;

public class GenreConfiguration : IEntityTypeConfiguration<Genre>
{
    public void Configure(EntityTypeBuilder<Genre> builder)
    {
        builder.ToTable("Genres");

        builder.HasKey(g => g.Id);

        builder.Property(g => g.Name)
            .IsRequired()
            .HasMaxLength(50);

        // Унікальний індекс: два жанри "Drama" база не прийме.
        builder.HasIndex(g => g.Name)
            .IsUnique();

        // Seed-дані жанрів. Перші чотири — ті, що вже є у фільмах (див. MovieConfiguration).
        builder.HasData(
            new Genre { Id = 1, Name = "Sci-Fi" },
            new Genre { Id = 2, Name = "Action" },
            new Genre { Id = 3, Name = "Thriller" },
            new Genre { Id = 4, Name = "Drama" },
            new Genre { Id = 5, Name = "Comedy" },
            new Genre { Id = 6, Name = "Animation" });
    }
}