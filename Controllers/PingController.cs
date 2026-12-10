using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoviesApi.Application.Movies;
using MoviesApi.Application.Movies.Dtos;
using MoviesApi.Infrastructure;
using MoviesApi.Infrastructure.Persistence;

namespace MoviesApi.Controllers;

[ApiController]
[Route("")]
public class PingController : ControllerBase
{
    private readonly EfMovieService _movieService;

    public PingController()
    {
        // контролер сам «збирає» все, що потрібно сервісу...
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer("Server=.;Database=MoviesApiDb;...")   // ...і знає рядок підключення
            .Options;
        var db = new AppDbContext(options);
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<MovieProfile>()).CreateMapper();

        _movieService = new EfMovieService(db, mapper);
    }


    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MovieDto>>> Get([FromQuery] MovieQueryParameters parameters)
    {
        var movies = await _movieService.GetAllAsync(parameters);
        return Ok(movies);
    }

    


}