using MoviesApi.Application.Movies.Dtos;

namespace MoviesApi.Application.Movies;

public interface IMovieCastService
{
    /// <summary>
    /// Отримати список акторів для фільму
    /// </summary>
    /// <param name="movieId"></param>
    /// <returns></returns>
    Task<IReadOnlyList<CastMemberDto>?> GetAsync(int movieId);
}