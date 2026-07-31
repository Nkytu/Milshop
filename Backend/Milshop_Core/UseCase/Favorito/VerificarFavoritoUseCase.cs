using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase.Favorito;

public class VerificarFavoritoUseCase
{
    private readonly IFavoritoRepository _favoritoRepository;

    public VerificarFavoritoUseCase(IFavoritoRepository favoritoRepository)
    {
        _favoritoRepository = favoritoRepository;
    }

    public async Task<bool> ExecuteAsync(string usuarioId, Guid produtoId)
    {
        return await _favoritoRepository.ExistsAsync(usuarioId, produtoId);
    }
}
