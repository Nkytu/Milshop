using Milshop.Core.Dto;

namespace Milshop.Core.Services.Interface;

public interface IObterFavoritosUseCase
{
    Task<List<ProdutoDto>> ExecutarAsync(int usuarioId);
}
