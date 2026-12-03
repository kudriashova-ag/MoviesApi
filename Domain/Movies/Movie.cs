using MoviesApi.Domain.Genres;

namespace MoviesApi.Domain.Movies;

//  Сутність - з чим працює програма
public class Movie
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int ReleaseYear { get; set; }
    public double Rating { get; set; }
    public int GenreId { get; set; } 

    public DateTime CreatedAtUtc { get; set; }

    public string? PosterPath { get; set; } = string.Empty;
    public string? ScriptPath { get; set; } = string.Empty; // шлях до сценарію

    //навігаційна властивість
    public Genre Genre { get; set; } = null!;

    // акторський склад (навігаційна властивість)
    public ICollection<MovieActor> Cast { get; set; } = new List<MovieActor>();
}