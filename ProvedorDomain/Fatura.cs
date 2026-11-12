using ProvedorDomain.Base;

namespace ProvedorDomain
{
    public class Fatura : BaseEntity
    {
        public Contrato Contrato { get; set; }

        public DateTime Competencia { get; set; } // mês de referência

        public DateTime DataVencimento { get; set; }

        public DateTime? DataPagamento { get; set; } // nula enquanto não for paga

        public decimal ValorTotal { get; set; }

        public string FormaPagamento { get; set; } // Boleto, PIX, Cartão

        public string Status { get; set; } // Aberta, Paga, Vencida, Cancelada

        public List<FaturaItem> Itens { get; set; }
    }
}
