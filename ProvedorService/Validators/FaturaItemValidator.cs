using ProvedorDomain;
using FluentValidation;

namespace ProvedorService.Validators
{
    public class FaturaItemValidator : AbstractValidator<FaturaItem>
    {
        public FaturaItemValidator()
        {
            RuleFor(i => i.Descricao)
                .NotNull().WithMessage("Descrição do item deve ser informada!")
                .NotEmpty().WithMessage("Descrição do item deve ser informada!")
                .Length(3, 100).WithMessage("Descrição do item deve conter entre 3 e 100 caracteres!");

            RuleFor(i => i.Valor)
                .NotEqual(0).WithMessage("Valor do item não pode ser 0!");
        }
    }
}
