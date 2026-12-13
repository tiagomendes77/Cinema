using CinemaDomain;
using FluentValidation;

namespace CinemaService.Validators
{
    public class GeneroValidator : AbstractValidator<Genero>
    {
        public GeneroValidator()
        {
            RuleFor(g => g.Nome)
                .NotEmpty().WithMessage("Gênero deve ser informado!")
                .Length(3, 50).WithMessage("Gênero deve conter entre 3 e 50 caracteres!");
        }
    }
}
