using ProvedorDomain.Base;

namespace ProvedorDomain
{
    public class Contrato : BaseEntity
    {
        public Cliente Cliente { get; set; }

        public Plano Plano { get; set; }

        public DateTime DataInicio { get; set; }

        public int DiaVencimento { get; set; }

        public decimal ValorMensal { get; set; } // valor combinado; pode diferir do valor atual do plano

        public string EnderecoInstalacao { get; set; }

        public string Status { get; set; } // Ativo, Suspenso, Cancelado
    }
}
