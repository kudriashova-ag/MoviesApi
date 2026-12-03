// шар між C#  і базою даних
using Microsoft.EntityFrameworkCore;
using MoviesApi.Domain.Genres;
using MoviesApi.Domain.Movies;

namespace MoviesApi.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    // Налаштування 
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // DbSet = таблиця Movies, в якій будут Movie
    // тепер можемо писати: _db.Movies.Where(...) в сервісі
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Genre> Genres => Set<Genre>();

    // Підключає клас конфігурацій до EF Core
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
    
}