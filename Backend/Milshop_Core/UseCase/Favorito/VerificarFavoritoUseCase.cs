using Milshop.Core.Services.Interface;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase;

public class VerificarFavoritoUseCase : IVerificarFavoritoUseCase
{
    private readonly IFavoritoRepository _favoritoRepository;

    public VerificarFavoritoUseCase(IFavoritoRepository favoritoRepository)
    {
        _favoritoRepository = favoritoRepository;
    }

    public async Task<bool> ExecutarAsync(int usuarioId, Guid produtoId)
    {
        return await _favoritoRepository.ExisteAsync(usuarioId, produtoId);
    }
}
