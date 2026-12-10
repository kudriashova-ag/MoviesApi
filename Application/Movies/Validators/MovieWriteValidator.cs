using FluentValidation;
using MoviesApi.Application.Genres;
using MoviesApi.Application.Movies.Dtos;

namespace MoviesApi.Application.Movies.Validators;

public abstract class MovieWriteValidator<T> : AbstractValidator<T> where T : IMovieWriteDto
{
    protected MovieWriteValidator(IGenreService genres)
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Назва фільму не може бути порожньою.")
            .MaximumLength(200)
            .WithName("Назва фільму");

        RuleFor(x => x.ReleaseYear)
            .GreaterThanOrEqualTo(1888)
            .LessThanOrEqualTo(_ => DateTime.UtcNow.Year)
            .WithName("Рік випуску");

        RuleFor(x => x.GenreId)
            .GreaterThan(0)
            // перевірити є genreId в БД в таблиці genres
            .MustAsync(async (genreId, _) => await genres.ExistsAsync(genreId))
            .WithMessage("Вказаний жанр не існує.")
            .WithName("Жанр");

        RuleFor(x => x.Rating)
            .InclusiveBetween(0, 10)
            .WithName("Рейтинг");
    }
}



public class CreateMovieDtoValidator : MovieWriteValidator<CreateMovieDto>
{
    public CreateMovieDtoValidator(IGenreService genres) : base(genres) { }
}

public class UpdateMovieDtoValidator : MovieWriteValidator<UpdateMovieDto>
{
    public UpdateMovieDtoValidator(IGenreService genres) : base(genres) { }
}