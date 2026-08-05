namespace Milshop.Core.Dto;

public class ProdutoDto
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int Estoque { get; set; }
    public string Categoria { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public bool Destaque { get; set; }
    public string? Imagens { get; set; }
    public int? UsuarioId { get; set; }
    public DateTime CriadoEm { get; set; }
    public UsuarioDto? Usuario { get; set; }
}
