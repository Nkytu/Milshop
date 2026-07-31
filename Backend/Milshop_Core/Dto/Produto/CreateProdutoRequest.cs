namespace Milshop.Core.Dto.Produto;

public record CreateProdutoRequest(string Nome, string Descricao, decimal Preco, int Estoque, string? Categoria, string? Cidade, string? Tipo, string? Imagens);
