using System.ComponentModel.DataAnnotations;

namespace MoviesApi.Application.Movies.Dtos;

// DTO для створення нового фільму (те, що клієнт надсилає в тілі POST-запиту)
public class CreateMovieDto: IMovieWriteDto
{
    public string Title { get; set; } = null!;
    public int ReleaseYear { get; set; }
    public int GenreId { get; set; }
    public double Rating { get; set; }
}