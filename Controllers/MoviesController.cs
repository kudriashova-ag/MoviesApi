using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using MoviesApi.Application.Movies;
using MoviesApi.Application.Movies.Dtos;
using MoviesApi.Web.Validation;

namespace MoviesApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[ApiExplorerSettings(GroupName = "v1")]
public class MoviesController : ControllerBase
{
    private readonly IMovieService _movieService;
    private readonly IValidator<CreateMovieDto> _createValidator;
    private readonly IValidator<UpdateMovieDto> _updateValidator;

    public MoviesController(
        IMovieService movieService,
        IValidator<CreateMovieDto> createValidator,
        IValidator<UpdateMovieDto> updateValidator)
    {
        _movieService = movieService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    /// <summary>
    /// Повертає всі фільми
    /// </summary>
    /// <param name="parameters"> Параметри запиту </param>
    /// <returns> Масив фільмів </returns>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<MovieDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MovieDto>>> GetAll([FromQuery] MovieQueryParameters parameters)
    {
        var movies = await _movieService.GetAllAsync(parameters);
        return Ok(movies);
    }

    /// <summary>
    /// Повертає фільм за id
    /// </summary>
    /// <param name="id">Ідентифікатор фільму</param>
    /// <returns>Фільм або 404, якщо його нема</returns>
    [HttpGet("{id:int:min(1)}")]
    [ProducesResponseType(typeof(MovieDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MovieDto>> GetById([FromRoute] int id)
    {
        var movie = await _movieService.GetByIdAsync(id);
        if (movie is null)
        {
            return NotFound();
        }
        return Ok(movie);
    }

    /// <summary>
    /// Створює новий фільм
    /// </summary>
    /// <param name="dto">Дані нового фільму</param>
    /// <returns>Створений фільм і адреса, за якою його можна знайти</returns>
    [HttpPost]
    [ProducesResponseType(typeof(MovieDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<MovieDto>> Create([FromBody] CreateMovieDto dto)
    {
        var validation = await _createValidator.ValidateAsync(dto);
        if (!validation.IsValid)
        {
            validation.AddToModelState(ModelState);
            return ValidationProblem(ModelState);
        }

        var created = await _movieService.CreateAsync(dto); // created = новий фільм в MovieDto
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Видаляє фільм
    /// </summary>
    /// <param name="id">Ідентифікатор фільму</param>
    /// <returns>204, якщо видалено; 404, якщо такого фільму нема</returns>
    [HttpDelete("{id:int:min(1)}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete([FromRoute] int id)
    {
        var deleted = await _movieService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
    }

    /// <summary>
    /// Оновлює фільм
    /// </summary>
    /// <param name="id">Ідентифікатор фільму</param>
    /// <param name="dto">Нові дані фільму</param>
    /// <returns>204, якщо видалено; 404, якщо такого фільму нема</returns>
    [HttpPut("{id:int:min(1)}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Update([FromRoute] int id, [FromBody] UpdateMovieDto dto)
    {
        var validation = await _updateValidator.ValidateAsync(dto);
        if (!validation.IsValid)
        {
            validation.AddToModelState(ModelState);
            return ValidationProblem(ModelState);
        }

        var updated = await _movieService.UpdateAsync(id, dto);
        if (!updated)
        {
            return NotFound();
        }
        return NoContent();
    }

}
