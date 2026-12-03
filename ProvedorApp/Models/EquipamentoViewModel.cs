namespace ProvedorApp.Models;

public class EquipamentoViewModel
{
    public int Id { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public string NumeroSerie { get; set; } = string.Empty;
    public string Mac { get; set; } = string.Empty;
    public int? ContratoId { get; set; }
    public string Situacao { get; set; } = string.Empty;
}
