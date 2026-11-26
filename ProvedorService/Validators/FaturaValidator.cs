using ProvedorDomain;
using FluentValidation;

namespace ProvedorService.Validators
{
    public class FaturaValidator : AbstractValidator<Fatura>
    {
        private static readonly string[] FormasPagamento = { "Boleto", "PIX", "Cartão" };
        private static readonly string[] StatusValidos = { "Aberta", "Paga", "Vencida", "Cancelada" };

        public FaturaValidator()
        {
            RuleFor(f => f.Contrato)
                .NotNull().WithMessage("Contrato deve ser informado!");

            RuleFor(f => f.DataVencimento)
                .GreaterThanOrEqualTo(f => f.Competencia)
                .WithMessage("Data de vencimento não pode ser anterior à competência!");

            RuleFor(f => f.Itens)
                .NotNull().WithMessage("Itens da fatura devem ser informados!")
                .NotEmpty().WithMessage("Deve haver pelo menos um item na fatura!")
                .ForEach(item => item.SetValidator(new FaturaItemValidator()));

            RuleFor(f => f.ValorTotal)
                .GreaterThanOrEqualTo(0).WithMessage("Valor total não pode ser negativo!");

            RuleFor(f => f.ValorTotal)
                .Equal(f => f.Itens.Sum(i => i.Valor))
                .When(f => f.Itens is not null && f.Itens.Count > 0)
                .WithMessage("Valor total deve ser igual à soma dos itens!");

            RuleFor(f => f.FormaPagamento)
                .NotNull().WithMessage("Forma de pagamento deve ser informada!")
                .NotEmpty().WithMessage("Forma de pagamento deve ser informada!")
                .Must(fp => FormasPagamento.Contains(fp, StringComparer.OrdinalIgnoreCase))
                .WithMessage("Forma de pagamento deve ser Boleto, PIX ou Cartão!");

            RuleFor(f => f.Status)
                .NotNull().WithMessage("Status deve ser informado!")
                .NotEmpty().WithMessage("Status deve ser informado!")
                .Must(s => StatusValidos.Contains(s, StringComparer.OrdinalIgnoreCase))
                .WithMessage("Status deve ser Aberta, Paga, Vencida ou Cancelada!");

            RuleFor(f => f.DataPagamento)
                .NotNull()
                .When(f => string.Equals(f.Status, "Paga", StringComparison.OrdinalIgnoreCase))
                .WithMessage("Data de pagamento deve ser informada para fatura paga!");

            RuleFor(f => f.DataPagamento)
                .Must(d => d <= DateTime.Now)
                .When(f => f.DataPagamento.HasValue)
                .WithMessage("Data de pagamento não pode ser futura!");
        }
    }
}
