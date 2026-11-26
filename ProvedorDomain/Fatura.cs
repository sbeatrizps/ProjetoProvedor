using ProvedorDomain.Base;

namespace ProvedorDomain
{
    public class Fatura : BaseEntity
    {
        public Contrato Contrato { get; set; }

        public DateTime Competencia { get; set; } 

        public DateTime DataVencimento { get; set; }

        public DateTime? DataPagamento { get; set; } 

        public decimal ValorTotal { get; set; }

        public string FormaPagamento { get; set; } 

        public string Status { get; set; }

        public List<FaturaItem> Itens { get; set; }
    }
}
