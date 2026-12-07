using FluentValidation;
using MoviesApi.Application.Movies.Dtos;

namespace MoviesApi.Application.Movies.Validators;

public class SetCastRoleDtoValidator : AbstractValidator<SetCastRoleDto>
{
    public SetCastRoleDtoValidator()
    {
        RuleFor(x => x.Role)
            .NotEmpty()
            .MaximumLength(100)
            .WithName("Роль");
    }
}