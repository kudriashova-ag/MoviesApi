namespace MoviesApi.Application.Movies.Dtos;

/// <summary>Роль актора у фільмі.</summary>
public class SetCastRoleDto
{
    /// <summary>Кого зіграв (обов'язково, до 100 символів).</summary>
    public string Role { get; set; } = string.Empty;
}
