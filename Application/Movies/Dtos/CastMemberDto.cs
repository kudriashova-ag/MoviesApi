namespace MoviesApi.Application.Movies.Dtos;

// як відображається один актор в фільмі
public class CastMemberDto
{
    public int ActorId { get; set; }
    public string ActorFullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}