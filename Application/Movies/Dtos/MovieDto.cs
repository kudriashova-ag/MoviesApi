namespace MoviesApi.Application.Movies.Dtos;

//  Dto - форма даних для клієнта
public class MovieDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int ReleaseYear { get; set; }
    public int GenreId { get; set; }
    public double Rating { get; set; }
    public string DisplayTitle { get; set; } = string.Empty;
    public string? PosterUrl { get; set; } = string.Empty;
    public string? ScriptPath { get; set; } = string.Empty;

    public string GenreName { get; set; } = string.Empty;
    
    // акторський склад
    public List<CastMemberDto> Cast { get; set; } = new List<CastMemberDto>();
}