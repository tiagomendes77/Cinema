namespace CinemaApp.Models;

public class IngressoViewModel
{
    public int Id { get; set; }
    public string Documento { get; set; } = string.Empty;
    public DateTime DataCompra { get; set; }
    public int SessaoId { get; set; }
    public string SessaoDescricao { get; set; } = string.Empty;
    public int QuantidadeItens { get; set; }
    public decimal ValorTotal { get; set; }
    public string FormaPagamento { get; set; } = string.Empty;
}
