using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using MoviesApi.Application.Movies;
using MoviesApi.Application.Movies.Dtos;
using MoviesApi.Domain.Movies;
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

    public async Task<SetCastOutcome> SetRoleAsync(int movieId, int actorId, SetCastRoleDto role)
    {
        if (!await _db.Movies.AnyAsync(m => m.Id == movieId))
        {
            return new SetCastOutcome(SetCastResult.MovieNotFound);
        }
        if (!await _db.Actors.AnyAsync(a => a.Id == actorId))
        {
            return new SetCastOutcome(SetCastResult.ActorNotFound);
        }

        var entry = await _db.MovieActors.FindAsync(movieId, actorId);

        SetCastResult result;
        // додати
        if (entry is null)
        {
            entry = new MovieActor
            {
                MovieId = movieId,
                ActorId = actorId,
                Role = role.Role
            };
            _db.MovieActors.Add(entry);
            result = SetCastResult.Added;
        }
        else
        {
            entry.Role = role.Role;
            result = SetCastResult.Updated;
        }

        await _db.SaveChangesAsync();

        await _db.Entry(entry).Reference(ma => ma.Actor).LoadAsync();
        return new SetCastOutcome(result, _mapper.Map<CastMemberDto>(entry));
    }
    
    public async Task<bool> RemoveAsync(int movieId, int actorId)
    {
        var entry = await _db.MovieActors.FindAsync(movieId, actorId);
        if (entry is null)
        {
            return false;
        }

        _db.MovieActors.Remove(entry);
        await _db.SaveChangesAsync();
        return true;
    }
}