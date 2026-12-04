using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using MoviesApi.Application.Movies;
using MoviesApi.Application.Movies.Dtos;
using MoviesApi.Infrastructure.Persistence;

namespace MoviesApi.Infrastructure.Movies;

public class EfMovieCastService: IMovieCastService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    public EfMovieCastService(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<CastMemberDto>?> GetAsync(int movieId)
    {
        if (!await _db.Movies.AnyAsync(m => m.Id == movieId))
        {
            return null;
        }
        
        return await _db.MovieActors
            .Where(ma => ma.MovieId == movieId)
            .OrderBy(ma => ma.Actor.FullName)
            .ProjectTo<CastMemberDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }
}