using ProvedorDomain.Base;

namespace ProvedorDomain
{
    public class Plano : BaseEntity
    {
        public string Nome { get; set; }

        public int VelocidadeDownload { get; set; } // em Mbps

        public int VelocidadeUpload { get; set; } // em Mbps

        public decimal Valor { get; set; } // mensalidade

        public string Tecnologia { get; set; } // Fibra, Rádio

        public bool Ativo { get; set; }
    }
}
