using ProvedorDomain.Base;

namespace ProvedorDomain
{
    public class FaturaItem : BaseEntity
    {
        public Fatura Fatura { get; set; }

        public string Descricao { get; set; } // Mensalidade, Taxa de instalação, Desconto, Multa

        public decimal Valor { get; set; } // desconto entra negativo
    }
}
