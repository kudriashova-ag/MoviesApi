using Microsoft.AspNetCore.Mvc;
using MoviesApi.Application.Movies;
using MoviesApi.Application.Movies.Dtos;

namespace MoviesApi.Controllers;

[ApiController]
[Route("api/movies/{movieId:int}/cast")]
[Produces("application/json")]
public class MovieCastController : ControllerBase
{
    private readonly IMovieCastService _cast;

    public MovieCastController(IMovieCastService cast)
    {
        _cast = cast;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CastMemberDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<CastMemberDto>>> GetAll(int movieId)
    {
        var cast = await _cast.GetAsync(movieId);
        return cast is null ? NotFound() : Ok(cast);
    }
}