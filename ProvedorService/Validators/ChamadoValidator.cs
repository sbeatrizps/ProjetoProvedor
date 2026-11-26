using ProvedorDomain;
using FluentValidation;

namespace ProvedorService.Validators
{
    public class ChamadoValidator : AbstractValidator<Chamado>
    {
        private static readonly string[] Tipos = { "Instalação", "Suporte", "Mudança de endereço", "Cancelamento" };
        private static readonly string[] StatusValidos = { "Aberto", "Em atendimento", "Concluído" };

        public ChamadoValidator()
        {
            RuleFor(c => c.Contrato)
                .NotNull().WithMessage("Contrato deve ser informado!");

            RuleFor(c => c.Tipo)
                .NotNull().WithMessage("Tipo deve ser informado!")
                .NotEmpty().WithMessage("Tipo deve ser informado!")
                .Must(t => Tipos.Contains(t, StringComparer.OrdinalIgnoreCase))
                .WithMessage("Tipo deve ser Instalação, Suporte, Mudança de endereço ou Cancelamento!");

            RuleFor(c => c.Descricao)
                .NotNull().WithMessage("Descrição deve ser informada!")
                .NotEmpty().WithMessage("Descrição deve ser informada!")
                .Length(5, 500).WithMessage("Descrição deve conter entre 5 e 500 caracteres!");

            RuleFor(c => c.DataAbertura)
                .LessThanOrEqualTo(DateTime.Now).WithMessage("Data de abertura não pode ser futura!");

            RuleFor(c => c.DataFechamento)
                .Must((chamado, data) => data >= chamado.DataAbertura)
                .When(c => c.DataFechamento.HasValue)
                .WithMessage("Data de fechamento não pode ser anterior à data de abertura!");

            RuleFor(c => c.Status)
                .NotNull().WithMessage("Status deve ser informado!")
                .NotEmpty().WithMessage("Status deve ser informado!")
                .Must(s => StatusValidos.Contains(s, StringComparer.OrdinalIgnoreCase))
                .WithMessage("Status deve ser Aberto, Em atendimento ou Concluído!");

            RuleFor(c => c.Solucao)
                .MaximumLength(500).WithMessage("Solução deve conter no máximo 500 caracteres!")
                .When(c => !string.IsNullOrEmpty(c.Solucao));

            When(c => string.Equals(c.Status, "Concluído", StringComparison.OrdinalIgnoreCase), () =>
            {
                RuleFor(c => c.DataFechamento)
                    .NotNull().WithMessage("Data de fechamento deve ser informada ao concluir o chamado!");
                RuleFor(c => c.Solucao)
                    .NotEmpty().WithMessage("Solução deve ser informada ao concluir o chamado!");
            });
        }
    }
}
