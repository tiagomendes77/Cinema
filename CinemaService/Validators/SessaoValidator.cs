using CinemaDomain;
using FluentValidation;

namespace CinemaService.Validators
{
    public class SessaoValidator : AbstractValidator<Sessao>
    {
        public SessaoValidator()
        {
            RuleFor(s => s.Filme)
                .NotNull().WithMessage("Filme deve ser informado!");

            RuleFor(s => s.Data)
                .Must(d => d > DateTime.Now)
                .WithMessage("Data da sessão deve ser futura!");

            RuleFor(s => s.Sala)
                .NotNull().WithMessage("Sala deve ser informada!");

            RuleFor(s => s.Preco)
                .GreaterThan(0).WithMessage("Preço deve ser maior que 0!");
        }
    }
}
