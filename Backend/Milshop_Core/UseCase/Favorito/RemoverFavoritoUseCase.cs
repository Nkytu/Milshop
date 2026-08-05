using Milshop.Core.Services.Interface;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase;

public class RemoverFavoritoUseCase : IRemoverFavoritoUseCase
{
    private readonly IFavoritoRepository _favoritoRepository;

    public RemoverFavoritoUseCase(IFavoritoRepository favoritoRepository)
    {
        _favoritoRepository = favoritoRepository;
    }

    public async Task ExecutarAsync(int usuarioId, Guid produtoId)
    {
        var favorito = await _favoritoRepository.ObterPorUsuarioEProdutoAsync(usuarioId, produtoId);
        if (favorito == null) return;

        await _favoritoRepository.ExcluirLogicoAsync(favorito.Id);
    }
}
