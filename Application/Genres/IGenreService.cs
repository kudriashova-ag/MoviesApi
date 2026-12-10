namespace MoviesApi.Application.Genres;

public interface IGenreService
{

    /// <summary>Чи є жанр з таким id. Потрібно перед створенням/зміною фільму.</summary>
    Task<bool> ExistsAsync(int id);

}