using Milshop.Core.Converters;
using Milshop.Core.Dto;
using Milshop.Core.Services.Interface;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase;

public class ObterFavoritosUseCase : IObterFavoritosUseCase
{
    private readonly IFavoritoRepository _favoritoRepository;

    public ObterFavoritosUseCase(IFavoritoRepository favoritoRepository)
    {
        _favoritoRepository = favoritoRepository;
    }

    public async Task<List<ProdutoDto>> ExecutarAsync(int usuarioId)
    {
        var favoritos = await _favoritoRepository.ObterPorUsuarioIdAsync(usuarioId);
        return FavoritoConverter.ToProdutoDto(favoritos).ToList();
    }
}
