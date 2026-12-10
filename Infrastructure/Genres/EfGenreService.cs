using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MoviesApi.Application.Genres;
using MoviesApi.Infrastructure.Persistence;

namespace MoviesApi.Infrastructure.Genres;

public class EfGenreService : IGenreService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    public EfGenreService(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        // AnyAsync → SELECT CASE WHEN EXISTS (…) — найдешевший спосіб спитати «чи є такий рядок».
        return await _db.Genres.AnyAsync(g => g.Id == id);
    }
}