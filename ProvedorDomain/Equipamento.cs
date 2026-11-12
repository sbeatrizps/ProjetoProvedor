using ProvedorDomain.Base;

namespace ProvedorDomain
{
    public class Equipamento : BaseEntity
    {
        public string Tipo { get; set; } // Roteador, ONU

        public string Modelo { get; set; }

        public string NumeroSerie { get; set; }

        public string Mac { get; set; }

        public Contrato? Contrato { get; set; } // nulo = em estoque; preenchido = em comodato
    }
}
