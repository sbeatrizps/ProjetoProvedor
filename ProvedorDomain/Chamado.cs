using ProvedorDomain.Base;

namespace ProvedorDomain
{
    public class Chamado : BaseEntity
    {
        public Contrato Contrato { get; set; }

        public string Tipo { get; set; } 

        public string Descricao { get; set; }

        public DateTime DataAbertura { get; set; }

        public DateTime? DataFechamento { get; set; }

        public string Status { get; set; }

        public string? Solucao { get; set; } 
    }
}
