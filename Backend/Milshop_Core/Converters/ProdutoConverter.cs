using Milshop.Core.Dto.Produto;
using Milshop.Core.Dto.Usuario;
using Milshop.Db.Model;

namespace Milshop.Core.Converters;

public static class ProdutoConverter
{
    public static Produto ToEntity(CreateProdutoRequest request, string usuarioId) => new()
    {
        Nome = request.Nome,
        Descricao = request.Descricao,
        Preco = request.Preco,
        Estoque = request.Estoque,
        Categoria = request.Categoria ?? string.Empty,
        Cidade = request.Cidade ?? string.Empty,
        Tipo = request.Tipo ?? string.Empty,
        UsuarioId = usuarioId,
        Imagens = request.Imagens,
        Ativo = true
    };

    public static void ApplyUpdate(Produto entity, CreateProdutoRequest request)
    {
        entity.Nome = request.Nome;
        entity.Descricao = request.Descricao;
        entity.Preco = request.Preco;
        entity.Estoque = request.Estoque;
        entity.Categoria = request.Categoria ?? string.Empty;
        entity.Cidade = request.Cidade ?? string.Empty;
        entity.Tipo = request.Tipo ?? string.Empty;
        entity.Imagens = request.Imagens;
    }

    public static ProdutoDto ToDto(Produto entity) => new(
        entity.Id,
        entity.Nome,
        entity.Descricao,
        entity.Preco,
        entity.Estoque,
        entity.Categoria,
        entity.Cidade,
        entity.Tipo,
        entity.Destaque,
        entity.Imagens,
        entity.UsuarioId,
        entity.CriadoEm,
        entity.Usuario is null ? null : UsuarioConverter.ToDto(entity.Usuario));

    public static IEnumerable<ProdutoDto> ToDto(IEnumerable<Produto> entities) =>
        entities.Select(ToDto);
}
