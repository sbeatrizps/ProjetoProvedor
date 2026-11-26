using ProvedorDomain.Base;

namespace ProvedorDomain
{
    public class Plano : BaseEntity
    {
        public string Nome { get; set; }

        public int VelocidadeDownload { get; set; } 

        public int VelocidadeUpload { get; set; }

        public decimal Valor { get; set; } 

        public string Tecnologia { get; set; } 

        public bool Ativo { get; set; }
    }
}
