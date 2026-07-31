using Milshop.Core.Converters;
using Milshop.Core.Dto.Produto;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase.Favorito;

public class ObterFavoritosUseCase
{
    private readonly IFavoritoRepository _favoritoRepository;

    public ObterFavoritosUseCase(IFavoritoRepository favoritoRepository)
    {
        _favoritoRepository = favoritoRepository;
    }

    public async Task<List<ProdutoDto>> ExecuteAsync(string usuarioId)
    {
        var favoritos = await _favoritoRepository.GetByUsuarioIdAsync(usuarioId);
        return FavoritoConverter.ToProdutoDto(favoritos).ToList();
    }
}
