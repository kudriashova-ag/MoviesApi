using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using MoviesApi.Application.Movies;
using MoviesApi.Application.Movies.Dtos;
using MoviesApi.Web.Validation;

namespace MoviesApi.Controllers;

[ApiController]
[Route("api/movies/{movieId:int}/cast")]
[Produces("application/json")]
public class MovieCastController : ControllerBase
{
    private readonly IMovieCastService _cast;
    private readonly IValidator<SetCastRoleDto> _roleValidator;

    public MovieCastController(IMovieCastService cast, IValidator<SetCastRoleDto> roleValidator)
    {
        _cast = cast;
        _roleValidator = roleValidator;
    }
   
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CastMemberDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<CastMemberDto>>> GetAll(int movieId)
    {
        var cast = await _cast.GetAsync(movieId);
        return cast is null ? NotFound() : Ok(cast);
    }

    [HttpPut("{actorId:int}")]
    public async Task<ActionResult<CastMemberDto>> SetRole(int movieId, int actorId, [FromBody] SetCastRoleDto role)
    {
        var validation = await _roleValidator.ValidateAsync(role);

        if (!validation.IsValid)
        {
            validation.AddToModelState(ModelState);
            return ValidationProblem(ModelState);
        }

        var outcome = await _cast.SetRoleAsync(movieId, actorId, role);
        return outcome.Result switch
        {
            SetCastResult.Added => CreatedAtAction(nameof(GetAll), new { movieId }, outcome.CastMember),
            SetCastResult.Updated => Ok(outcome.CastMember),
            SetCastResult.MovieNotFound => NotFound($"Movie with id {movieId} not found"),
            _ => NotFound($"Actor with id {actorId} not found")
        };
    }

    [HttpDelete("{actorId:int}")]
    public async Task<ActionResult> Remove(int movieId, int actorId)
    {
        return await _cast.RemoveAsync(movieId, actorId) ? NoContent() : NotFound();
    }

}