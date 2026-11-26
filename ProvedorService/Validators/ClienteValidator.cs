using ProvedorDomain;
using FluentValidation;

namespace ProvedorService.Validators
{
    public class ClienteValidator : AbstractValidator<Cliente>
    {
        public ClienteValidator()
        {
            RuleFor(c => c.Nome)
                .NotNull().WithMessage("Nome deve ser informado!")
                .NotEmpty().WithMessage("Nome deve ser informado!")
                .Length(3, 100).WithMessage("Nome deve conter entre 3 e 100 caracteres!");

            RuleFor(c => c.Documento)
                .NotNull().WithMessage("Documento deve ser informado!")
                .NotEmpty().WithMessage("Documento deve ser informado!")
                .MaximumLength(18).WithMessage("Documento deve conter no máximo 18 caracteres!")
                .Must(d => SomenteDigitos(d).Length == 11 || SomenteDigitos(d).Length == 14)
                .WithMessage("Documento deve ser um CPF (11 dígitos) ou CNPJ (14 dígitos)!");

            RuleFor(c => c.Email)
                .EmailAddress().WithMessage("E-mail inválido!")
                .MaximumLength(100).WithMessage("E-mail deve conter no máximo 100 caracteres!")
                .When(c => !string.IsNullOrEmpty(c.Email));

            RuleFor(c => c.Telefone)
                .MaximumLength(20).WithMessage("Telefone deve conter no máximo 20 caracteres!")
                .When(c => !string.IsNullOrEmpty(c.Telefone));

            RuleFor(c => c.DataCadastro)
                .LessThanOrEqualTo(DateTime.Now).WithMessage("Data de cadastro não pode ser futura!");
        }

        private static string SomenteDigitos(string? valor)
        {
            return new string((valor ?? string.Empty).Where(char.IsDigit).ToArray());
        }
    }
}
