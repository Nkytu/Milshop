using Milshop.Core.Dto.Produto;
using Milshop.Db.Model;

namespace Milshop.Core.Converters;

public static class FavoritoConverter
{
    public static ProdutoDto ToProdutoDto(Favorito entity) =>
        ProdutoConverter.ToDto(entity.Produto);

    public static IEnumerable<ProdutoDto> ToProdutoDto(IEnumerable<Favorito> entities) =>
        entities.Select(ToProdutoDto);
}
