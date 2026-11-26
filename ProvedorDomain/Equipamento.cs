using ProvedorDomain.Base;

namespace ProvedorDomain
{
    public class Equipamento : BaseEntity
    {
        public string Tipo { get; set; } 

        public string Modelo { get; set; }

        public string NumeroSerie { get; set; }

        public string Mac { get; set; }

        public Contrato? Contrato { get; set; } 
    }
}
