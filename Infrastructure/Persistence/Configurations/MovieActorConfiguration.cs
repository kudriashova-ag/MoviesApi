using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoviesApi.Domain.Movies;

namespace MoviesApi.Infrastructure.Persistence.Configurations;

public class MovieActorConfiguration : IEntityTypeConfiguration<MovieActor>
{
    public void Configure(EntityTypeBuilder<MovieActor> builder)
    {
        builder.ToTable("MovieActors");

        // пара ma.MovieId, ma.ActorId унікальна, бо один актор може грати в одному фільмі лише одну роль
        builder.HasKey(ma => new { ma.MovieId, ma.ActorId });

        builder.Property(ma => ma.Role)
            .IsRequired()
            .HasMaxLength(100);

        // у фільма багато акторів 
        builder.HasOne(ma => ma.Movie)
            .WithMany(m => m.Cast)
            .HasForeignKey(ma => ma.MovieId)
            .OnDelete(DeleteBehavior.Cascade);

        // у актора багато фільмів
        builder.HasOne(ma => ma.Actor)
            .WithMany(a => a.Filmography)
            .HasForeignKey(ma => ma.ActorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
           new MovieActor { MovieId = 1, ActorId = 1, Role = "Dom Cobb" },
           new MovieActor { MovieId = 1, ActorId = 2, Role = "Arthur" },
           new MovieActor { MovieId = 1, ActorId = 3, Role = "Miles" },
           new MovieActor { MovieId = 1, ActorId = 11, Role = "Robert Fischer" },
           new MovieActor { MovieId = 2, ActorId = 4, Role = "Bruce Wayne" },
           new MovieActor { MovieId = 2, ActorId = 5, Role = "Joker" },
           new MovieActor { MovieId = 2, ActorId = 3, Role = "Alfred" },
           new MovieActor { MovieId = 2, ActorId = 11, Role = "Jonathan Crane" },
           new MovieActor { MovieId = 3, ActorId = 6, Role = "Cooper" },
           new MovieActor { MovieId = 3, ActorId = 7, Role = "Brand" },
           new MovieActor { MovieId = 3, ActorId = 3, Role = "Professor Brand" },
           new MovieActor { MovieId = 4, ActorId = 8, Role = "Kim Ki-taek" },
           new MovieActor { MovieId = 5, ActorId = 9, Role = "Andy Dufresne" },
           new MovieActor { MovieId = 5, ActorId = 10, Role = "Ellis Redding" });
    }
}
