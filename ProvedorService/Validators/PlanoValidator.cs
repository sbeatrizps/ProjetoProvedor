using ProvedorDomain;
using FluentValidation;

namespace ProvedorService.Validators
{
    public class PlanoValidator : AbstractValidator<Plano>
    {
        private static readonly string[] Tecnologias = { "Fibra", "Rádio" };

        public PlanoValidator()
        {
            RuleFor(p => p.Nome)
                .NotNull().WithMessage("Nome deve ser informado!")
                .NotEmpty().WithMessage("Nome deve ser informado!")
                .Length(3, 50).WithMessage("Nome deve conter entre 3 e 50 caracteres!");

            RuleFor(p => p.VelocidadeDownload)
                .GreaterThan(0).WithMessage("Velocidade de download deve ser maior que 0!");

            RuleFor(p => p.VelocidadeUpload)
                .GreaterThan(0).WithMessage("Velocidade de upload deve ser maior que 0!");

            RuleFor(p => p.Valor)
                .GreaterThan(0).WithMessage("Valor deve ser maior que 0!");

            RuleFor(p => p.Tecnologia)
                .NotNull().WithMessage("Tecnologia deve ser informada!")
                .NotEmpty().WithMessage("Tecnologia deve ser informada!")
                .Must(t => Tecnologias.Contains(t, StringComparer.OrdinalIgnoreCase))
                .WithMessage("Tecnologia deve ser Fibra ou Rádio!");
        }
    }
}
