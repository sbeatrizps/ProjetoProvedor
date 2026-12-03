namespace ProvedorApp.Models;

public class ContratoViewModel
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public string ClienteNome { get; set; } = string.Empty;
    public int PlanoId { get; set; }
    public string PlanoNome { get; set; } = string.Empty;
    public DateTime DataInicio { get; set; }
    public int DiaVencimento { get; set; }
    public decimal ValorMensal { get; set; }
    public string EnderecoInstalacao { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;

    public string Descricao => $"#{Id} - {ClienteNome} - {PlanoNome}";
}
