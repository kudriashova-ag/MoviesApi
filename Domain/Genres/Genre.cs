using MoviesApi.Domain.Movies;

namespace MoviesApi.Domain.Genres;

public class Genre
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    // навігаційна властивість 
    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
