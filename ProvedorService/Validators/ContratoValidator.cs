using ProvedorDomain;
using FluentValidation;

namespace ProvedorService.Validators
{
    public class ContratoValidator : AbstractValidator<Contrato>
    {
        private static readonly string[] StatusValidos = { "Ativo", "Suspenso", "Cancelado" };

        public ContratoValidator()
        {
            RuleFor(c => c.Cliente)
                .NotNull().WithMessage("Cliente deve ser informado!");

            RuleFor(c => c.Plano)
                .NotNull().WithMessage("Plano deve ser informado!");

            RuleFor(c => c.DiaVencimento)
                .InclusiveBetween(1, 28).WithMessage("Dia de vencimento deve estar entre 1 e 28!");

            RuleFor(c => c.ValorMensal)
                .GreaterThan(0).WithMessage("Valor mensal deve ser maior que 0!");

            RuleFor(c => c.EnderecoInstalacao)
                .NotNull().WithMessage("Endereço de instalação deve ser informado!")
                .NotEmpty().WithMessage("Endereço de instalação deve ser informado!")
                .Length(5, 200).WithMessage("Endereço de instalação deve conter entre 5 e 200 caracteres!");

            RuleFor(c => c.Status)
                .NotNull().WithMessage("Status deve ser informado!")
                .NotEmpty().WithMessage("Status deve ser informado!")
                .Must(s => StatusValidos.Contains(s, StringComparer.OrdinalIgnoreCase))
                .WithMessage("Status deve ser Ativo, Suspenso ou Cancelado!");
        }
    }
}
