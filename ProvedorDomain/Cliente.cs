using ProvedorDomain.Base;

namespace ProvedorDomain
{
    public class Cliente : BaseEntity
    {
        public string Nome { get; set; }

        public string Documento { get; set; } // CPF ou CNPJ

        public string Email { get; set; }

        public string Telefone { get; set; }

        public DateTime DataCadastro { get; set; }
    }
}
