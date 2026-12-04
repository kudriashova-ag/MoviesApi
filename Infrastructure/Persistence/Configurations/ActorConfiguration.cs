using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoviesApi.Domain.Actors;

namespace MoviesApi.Infrastructure.Persistence.Configurations;

public class ActorConfiguration : IEntityTypeConfiguration<Actor>
{
    public void Configure(EntityTypeBuilder<Actor> builder)
    {
        builder.ToTable("Actors");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.FullName)
            .IsRequired()
            .HasMaxLength(100);


        builder.HasIndex(a => a.FullName);

        // Seed-актори для фільмів із MovieConfiguration. Id — вручну, як завжди для HasData.
        builder.HasData(
            new Actor { Id = 1, FullName = "Leonardo DiCaprio", BirthYear = 1974 },
            new Actor { Id = 2, FullName = "Joseph Gordon-Levitt", BirthYear = 1981 },
            new Actor { Id = 3, FullName = "Michael Caine", BirthYear = 1933 },
            new Actor { Id = 4, FullName = "Christian Bale", BirthYear = 1974 },
            new Actor { Id = 5, FullName = "Heath Ledger", BirthYear = 1979 },
            new Actor { Id = 6, FullName = "Matthew McConaughey", BirthYear = 1969 },
            new Actor { Id = 7, FullName = "Anne Hathaway", BirthYear = 1982 },
            new Actor { Id = 8, FullName = "Song Kang-ho", BirthYear = 1967 },
            new Actor { Id = 9, FullName = "Tim Robbins", BirthYear = 1958 },
            new Actor { Id = 10, FullName = "Morgan Freeman", BirthYear = 1937 },
            new Actor { Id = 11, FullName = "Cillian Murphy", BirthYear = 1976 });
    }
}