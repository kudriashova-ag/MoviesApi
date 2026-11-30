using Microsoft.AspNetCore.Mvc;
using MoviesApi.Application.Files;
using MoviesApi.Application.Movies;
using MoviesApi.Application.Movies.Dtos;

namespace MoviesApi.Controllers;

[ApiController]
[Route("api/movies/{id:int}")]
public class MovieFilesController : ControllerBase
{
    private const long PosterRequestLimit = 3 * 1024 * 1024;
    private const long ScriptRequestLimit = 11 * 1024 * 1024;


    private readonly IFileStorageService _storage;
    private readonly IMovieFileService _files;

    public MovieFilesController(IFileStorageService storage, IMovieFileService files)
    {
        _storage = storage;
        _files = files;
    }


    [HttpPut("poster")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(PosterRequestLimit)]
    public async Task<ActionResult<MovieDto>> UploadPoster(int id, IFormFile file)
    {
        await using var content = file.OpenReadStream();
        var upload = new UploadedFile(content, file.FileName, file.Length);
        // Валідація зображення
        var error = await FileValidator.ValidateAsync(upload, FileRules.Poster);
        if (error is not null)
        {
            ModelState.AddModelError(nameof(file), error);
            return ValidationProblem(ModelState);
        }

        var movie = await _files.SetPosterAsync(id, upload);
        return movie is null ? NotFound() : Ok(movie);
    }

    /// <summary>Видалити постер.</summary>
    /// <response code="204">Постер видалено (або його й не було).</response>
    /// <response code="404">Фільму з таким id немає.</response>
    [HttpDelete("poster")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePoster(int id)
    {
        return await _files.DeletePosterAsync(id) ? NoContent() : NotFound();
    }

    /// <summary>Завантажити або замінити сценарій (pdf, до 10 МБ). Файл приватний.</summary>
    /// <response code="200">Сценарій збережено; у відповіді — фільм із hasScript: true.</response>
    /// <response code="400">Файла немає, він порожній, завеликий (або весь запит більший за 11 МБ), не pdf.</response>
    /// <response code="404">Фільму з таким id немає.</response>
    [HttpPut("script")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(ScriptRequestLimit)]
    [ProducesResponseType(typeof(MovieDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MovieDto>> UploadScript(int id, IFormFile file)
    {
        await using var content = file.OpenReadStream();
        var upload = new UploadedFile(content, file.FileName, file.Length);

        var error = await FileValidator.ValidateAsync(upload, FileRules.Script);
        if (error is not null)
        {
            ModelState.AddModelError(nameof(file), error);
            return ValidationProblem(ModelState);
        }

        var movie = await _files.SetScriptAsync(id, upload);
        return movie is null ? NotFound() : Ok(movie);
    }

}