using ProvedorDomain.Base;

namespace ProvedorDomain
{
    public class Chamado : BaseEntity
    {
        public Contrato Contrato { get; set; }

        public string Tipo { get; set; } // Instalação, Suporte, Mudança de endereço, Cancelamento

        public string Descricao { get; set; }

        public DateTime DataAbertura { get; set; }

        public DateTime? DataFechamento { get; set; } // nula enquanto estiver aberto

        public string Status { get; set; } // Aberto, Em atendimento, Concluído

        public string? Solucao { get; set; } // preenchida ao concluir
    }
}
