using MoviesApi.Domain.Movies;

namespace MoviesApi.Domain.Actors;

public class Actor
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public int? BirthYear { get; set; }

    // Фільмографія (навігаційна властивість)
    public ICollection<MovieActor> Filmography { get; set; } = new List<MovieActor>();

}