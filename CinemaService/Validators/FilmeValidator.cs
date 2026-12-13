using CinemaDomain;
using FluentValidation;

namespace CinemaService.Validators
{
    public class FilmeValidator : AbstractValidator<Filme>
    {
        public FilmeValidator()
        {
            RuleFor(f => f.Nome)
                .NotEmpty().WithMessage("Nome deve ser informado!")
                .Length(2, 50).WithMessage("Nome deve conter entre 2 e 50 caracteres!");

            RuleFor(f => f.Classificacao)
                .NotEmpty().WithMessage("Classificação deve ser informada!")
                .Length(1, 20).WithMessage("Classificação deve conter entre 1 e 20 caracteres!");

            RuleFor(f => f.Genero)
                .NotNull().WithMessage("Gênero deve ser informado!");

            RuleFor(f => f.Duracao)
                .GreaterThan(0).WithMessage("Duração deve ser maior que 0!");
        }
    }
}
