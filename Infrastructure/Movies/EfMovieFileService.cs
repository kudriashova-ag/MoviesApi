using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MoviesApi.Application.Files;
using MoviesApi.Application.Movies;
using MoviesApi.Application.Movies.Dtos;
using MoviesApi.Infrastructure.Persistence;

namespace MoviesApi.Infrastructure.Movies;

public class EfMovieFileService : IMovieFileService
{
    private readonly AppDbContext _db;
    private readonly IFileStorageService _storage;
    private readonly IMapper _mapper;

    public EfMovieFileService(AppDbContext db, IFileStorageService storage, IMapper mapper)
    {
        _db = db;
        _storage = storage;
        _mapper = mapper;
    }

    public async Task<MovieDto?> SetPosterAsync(int movieId, UploadedFile file)
    {
        var movie = await _db.Movies.FindAsync(movieId);
        if (movie is null) return null;

        // 1. Зберігаємо новий постер  file
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var newPath = await _storage.SaveAsync(file.Content, "poster", extension, StorageZone.Public);
        var oldPath = movie.PosterPath;

        // 2. При успіху 1 кроку - записуємо в БД новий шлях
        movie.PosterPath = newPath;
        try
        {
            await _db.SaveChangesAsync();
        }
        catch
        {
            await _storage.DeleteAsync(newPath, StorageZone.Public);
            throw;
        }

        // 3. Видалити старий файл постера
        if (!string.IsNullOrWhiteSpace(oldPath))
        {
            await _storage.DeleteAsync(oldPath, StorageZone.Public);
        }

        return _mapper.Map<MovieDto>(movie);
    }

    public async Task<bool> DeletePosterAsync(int movieId)
    {
        var movie = await _db.Movies.FindAsync(movieId);
        if (movie is null) return false;

        var oldPath = movie.PosterPath;
        movie.PosterPath = null;
        await _db.SaveChangesAsync();

        // Той самий порядок: спочатку база, потім диск.
        if (!string.IsNullOrWhiteSpace(oldPath))
            await _storage.DeleteAsync(oldPath, StorageZone.Public);

        return true;
    }

    public async Task<MovieDto?> SetScriptAsync(int movieId, UploadedFile file)
    {
        var movie = await _db.Movies.FindAsync(movieId);
        if (movie is null) return null;

        // Усе як із постером, але зона — Private: файл ляже в storage/, а не в wwwroot.
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var newPath = await _storage.SaveAsync(file.Content, "scripts", extension, StorageZone.Private);
        var oldPath = movie.ScriptPath;

        movie.ScriptPath = newPath;
        try
        {
            await _db.SaveChangesAsync();
        }
        catch
        {
            await _storage.DeleteAsync(newPath, StorageZone.Private);
            throw;
        }

        if (!string.IsNullOrWhiteSpace(oldPath))
            await _storage.DeleteAsync(oldPath, StorageZone.Private);

        return _mapper.Map<MovieDto>(movie);
    }

    public async Task<bool> HasScriptAsync(int movieId)
    {
        return await _db.Movies.AnyAsync(m => m.Id == movieId && !string.IsNullOrWhiteSpace(m.ScriptPath));
    }

    public async Task<DownloadFile?> GetScriptAsync(int movieId)
    {
        // Беремо лише два стовпці — сутність цілком тут не потрібна.
        var movie = await _db.Movies
            .Where(m => m.Id == movieId)
            .Select(m => new { m.Title, m.ScriptPath })
            .FirstOrDefaultAsync();

        if (string.IsNullOrWhiteSpace(movie?.ScriptPath)) return null;

        var content = await _storage.OpenReadAsync(movie.ScriptPath, StorageZone.Private);
        if (content is null) return null;   // запис у базі є, а файлу на диску вже немає

        // Ім'я для збереження складаємо самі — з назви фільму, а не з імені, яке колись надіслав клієнт.
        return new DownloadFile(content, "application/pdf", $"{movie.Title} - script.pdf");
    }
}