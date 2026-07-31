using Milshop.Core.Dto.Usuario;

namespace Milshop.Core.Dto.Produto;

public record ProdutoDto(
    Guid Id,
    string Nome,
    string Descricao,
    decimal Preco,
    int Estoque,
    string Categoria,
    string Cidade,
    string Tipo,
    bool Destaque,
    string? Imagens,
    string? UsuarioId,
    DateTime CriadoEm,
    UsuarioDto? Usuario);
