using CinemaDomain;
using FluentValidation;

namespace CinemaService.Validators
{
    public class IngressoValidator : AbstractValidator<Ingresso>
    {
        public IngressoValidator()
        {
            RuleFor(i => i.Documento)
                .NotEmpty().WithMessage("Documento deve ser informado!")
                .Length(11, 20).WithMessage("Documento deve conter entre 11 e 20 caracteres!");

            RuleFor(i => i.DataCompra)
                .Must(d => d <= DateTime.Now.AddMinutes(1))
                .WithMessage("Data de compra não pode ser futura!");

            RuleFor(i => i.Sessao)
                .NotNull().WithMessage("Sessão deve ser informada!");

            RuleFor(i => i.IngressoItens)
                .NotNull().WithMessage("Itens do ingresso devem ser informados!")
                .NotEmpty().WithMessage("Deve haver pelo menos um item no ingresso!")
                .Must(itens => itens == null || itens.Select(x => (x.Fileira, x.Assento)).Distinct().Count() == itens.Count)
                .WithMessage("Não é permitido repetir o mesmo assento no ingresso!")
                .ForEach(item => item.SetValidator(new IngressoItemValidator()));

            RuleFor(i => i)
                .Must(i => i.Sessao == null || i.Sessao.Sala == null || i.IngressoItens == null || i.IngressoItens.All(
                    item => item.Fileira <= i.Sessao.Sala.Fileiras && item.Assento <= i.Sessao.Sala.Assentos))
                .WithMessage("Existe assento ou fileira fora do limite da sala selecionada!");

            RuleFor(i => i.ValorTotal)
                .GreaterThan(0).WithMessage("Valor total deve ser maior que 0!");

            RuleFor(i => i.FormaPagamento)
                .NotEmpty().WithMessage("Forma de pagamento deve ser informada!")
                .Length(3, 50).WithMessage("Forma de pagamento deve conter entre 3 e 50 caracteres!");
        }
    }
}
