namespace MoviesApi.Application.Movies.Dtos;

public interface IMovieWriteDto
{
    string Title { get; }
    int ReleaseYear { get; }
    int GenreId { get; }
    double Rating { get; }
}