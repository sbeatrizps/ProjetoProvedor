using ProvedorDomain;
using FluentValidation;

namespace ProvedorService.Validators
{
    public class EquipamentoValidator : AbstractValidator<Equipamento>
    {
        private static readonly string[] Tipos = { "Roteador", "ONU" };

        public EquipamentoValidator()
        {
            RuleFor(e => e.Tipo)
                .NotNull().WithMessage("Tipo deve ser informado!")
                .NotEmpty().WithMessage("Tipo deve ser informado!")
                .Must(t => Tipos.Contains(t, StringComparer.OrdinalIgnoreCase))
                .WithMessage("Tipo deve ser Roteador ou ONU!");

            RuleFor(e => e.Modelo)
                .NotNull().WithMessage("Modelo deve ser informado!")
                .NotEmpty().WithMessage("Modelo deve ser informado!")
                .Length(2, 50).WithMessage("Modelo deve conter entre 2 e 50 caracteres!");

            RuleFor(e => e.NumeroSerie)
                .NotNull().WithMessage("Número de série deve ser informado!")
                .NotEmpty().WithMessage("Número de série deve ser informado!")
                .MaximumLength(50).WithMessage("Número de série deve conter no máximo 50 caracteres!");

            RuleFor(e => e.Mac)
                .NotNull().WithMessage("MAC deve ser informado!")
                .NotEmpty().WithMessage("MAC deve ser informado!")
                .Matches("^([0-9A-Fa-f]{2}[:-]){5}[0-9A-Fa-f]{2}$")
                .WithMessage("MAC deve estar no formato AA:BB:CC:DD:EE:FF!");

        }
    }
}
