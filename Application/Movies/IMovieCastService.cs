using MoviesApi.Application.Movies.Dtos;

namespace MoviesApi.Application.Movies;

public enum SetCastResult
{
    Added,
    Updated,
    MovieNotFound,
    ActorNotFound
}

public record SetCastOutcome(SetCastResult Result, CastMemberDto? CastMember = null);

public interface IMovieCastService
{
    /// <summary>
    /// Отримати список акторів для фільму
    /// </summary>
    /// <param name="movieId"></param>
    /// <returns></returns>
    Task<IReadOnlyList<CastMemberDto>?> GetAsync(int movieId);

    /// <summary>
    /// Додати актора до фільму або змінює його роль, якщо актор вже є у фільмі
    /// </summary>
    Task<SetCastOutcome> SetRoleAsync(int movieId, int actorId, SetCastRoleDto role);

    Task<bool> RemoveAsync(int movieId, int actorId);
}