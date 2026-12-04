using AutoMapper;
using MoviesApi.Application.Movies.Dtos;
using MoviesApi.Domain.Movies;

namespace MoviesApi.Application.Movies;

/// <summary>
/// Усі правила маппінгу (перетворення одного об'єкту в інший)
/// </summary>
public class MovieProfile : Profile
{
    public MovieProfile()
    {
        CreateMap<MovieActor, CastMemberDto>();

        // Movie -> MovieDto  
        // поля з однаковими назвами копіює самі

        //  GenreName  розбирає Genre + Name і бере source.Genre.Name.
        //  GenreId мапиться за збігом імені
        CreateMap<Movie, MovieDto>()
            .ForMember(d => d.DisplayTitle, o => o.MapFrom(m => $"{m.Title} ({m.ReleaseYear})"))
            .ForMember(d => d.PosterUrl, o => o.MapFrom(s => s.PosterPath == null ? null : "/uploads/" + s.PosterPath))
            .ForMember(d => d.Cast, o => o.MapFrom(s => s.Cast.OrderBy(c => c.Actor.FullName)));


        // CreateMovieDto -> Movie
        CreateMap<CreateMovieDto, Movie>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CreatedAtUtc, o => o.Ignore())
            .ForMember(d => d.PosterPath, o => o.Ignore())
            .ForMember(d => d.ScriptPath, o => o.Ignore())
            .ForMember(d => d.Genre, o => o.Ignore())
            .ForMember(d => d.Cast, o => o.Ignore())
            ;
        
        // UpdateMovieDto -> Movie
        CreateMap<UpdateMovieDto, Movie>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CreatedAtUtc, o => o.Ignore())
            .ForMember(d => d.PosterPath, o => o.Ignore())
            .ForMember(d => d.ScriptPath, o => o.Ignore())
            .ForMember(d => d.Genre, o => o.Ignore())
            .ForMember(d => d.Cast, o => o.Ignore());
    }
}