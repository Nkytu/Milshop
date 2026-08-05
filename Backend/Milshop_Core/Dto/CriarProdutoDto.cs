namespace Milshop.Core.Dto;

public class CriarProdutoDto
{
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int Estoque { get; set; }
    public string? Categoria { get; set; }
    public string? Cidade { get; set; }
    public string? Tipo { get; set; }
    public string? Imagens { get; set; }
}
