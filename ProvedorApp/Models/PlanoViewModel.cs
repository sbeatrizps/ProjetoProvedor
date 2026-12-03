namespace ProvedorApp.Models;

public class PlanoViewModel
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int VelocidadeDownload { get; set; }
    public int VelocidadeUpload { get; set; }
    public decimal Valor { get; set; }
    public string Tecnologia { get; set; } = string.Empty;
    public bool Ativo { get; set; }
}
