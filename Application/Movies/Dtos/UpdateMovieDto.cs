namespace MoviesApi.Application.Movies.Dtos;

/// <summary>
/// DTO для оновлення існуючого фільму (те, що клієнт надсилає в тілі PUT-запиту)
/// </summary>
public class UpdateMovieDto: IMovieWriteDto
{
    public string Title { get; set; } = null!;
    public int ReleaseYear { get; set; }
    public int GenreId { get; set; }
    public double Rating { get; set; }
}