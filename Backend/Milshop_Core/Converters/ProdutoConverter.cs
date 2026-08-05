using Milshop.Core.Dto;
using Milshop.Db.Model;

namespace Milshop.Core.Converters;

public static class ProdutoConverter
{
    public static Produto ToEntity(CriarProdutoDto dto, int usuarioId) => new()
    {
        Nome = dto.Nome,
        Descricao = dto.Descricao,
        Preco = dto.Preco,
        Estoque = dto.Estoque,
        Categoria = dto.Categoria ?? string.Empty,
        Cidade = dto.Cidade ?? string.Empty,
        Tipo = dto.Tipo ?? string.Empty,
        UsuarioId = usuarioId,
        Imagens = dto.Imagens,
        Ativo = true
    };

    public static void ApplyUpdate(Produto entity, CriarProdutoDto dto)
    {
        entity.Nome = dto.Nome;
        entity.Descricao = dto.Descricao;
        entity.Preco = dto.Preco;
        entity.Estoque = dto.Estoque;
        entity.Categoria = dto.Categoria ?? string.Empty;
        entity.Cidade = dto.Cidade ?? string.Empty;
        entity.Tipo = dto.Tipo ?? string.Empty;
        entity.Imagens = dto.Imagens;
    }

    public static ProdutoDto ToDto(Produto entity) => new()
    {
        Id = entity.Id,
        Nome = entity.Nome,
        Descricao = entity.Descricao,
        Preco = entity.Preco,
        Estoque = entity.Estoque,
        Categoria = entity.Categoria,
        Cidade = entity.Cidade,
        Tipo = entity.Tipo,
        Destaque = entity.Destaque,
        Imagens = entity.Imagens,
        UsuarioId = entity.UsuarioId,
        CriadoEm = entity.CriadoEm,
        Usuario = entity.Usuario is null ? null : UsuarioConverter.ToDto(entity.Usuario)
    };

    public static IEnumerable<ProdutoDto> ToDto(IEnumerable<Produto> entities) =>
        entities.Select(ToDto);
}
