namespace ProvedorApp.Models;

public class ChamadoViewModel
{
    public int Id { get; set; }
    public int ContratoId { get; set; }
    public string Cliente { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime DataAbertura { get; set; }
    public DateTime? DataFechamento { get; set; }
}
