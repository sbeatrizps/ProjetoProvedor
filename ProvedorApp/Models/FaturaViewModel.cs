namespace ProvedorApp.Models;

public class FaturaViewModel
{
    public int Id { get; set; }
    public int ContratoId { get; set; }
    public string Cliente { get; set; } = string.Empty;
    public DateTime Competencia { get; set; }
    public DateTime DataVencimento { get; set; }
    public DateTime? DataPagamento { get; set; }
    public decimal ValorTotal { get; set; }
    public string FormaPagamento { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}
