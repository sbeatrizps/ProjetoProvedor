using ProvedorDomain.Base;

namespace ProvedorDomain
{
    public class FaturaItem : BaseEntity
    {
        public Fatura Fatura { get; set; }

        public string Descricao { get; set; }

        public decimal Valor { get; set; } 
    }
}
