using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase.Favorito;

public class RemoverFavoritoUseCase
{
    private readonly IFavoritoRepository _favoritoRepository;

    public RemoverFavoritoUseCase(IFavoritoRepository favoritoRepository)
    {
        _favoritoRepository = favoritoRepository;
    }

    public async Task ExecuteAsync(string usuarioId, Guid produtoId)
    {
        var favorito = await _favoritoRepository.GetByUsuarioAndProdutoAsync(usuarioId, produtoId);
        if (favorito == null) return;

        await _favoritoRepository.SoftDeleteAsync(favorito.Id);
    }
}
