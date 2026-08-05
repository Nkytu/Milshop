namespace Milshop.Core.Services.Interface;

public interface IVerificarFavoritoUseCase
{
    Task<bool> ExecutarAsync(int usuarioId, Guid produtoId);
}
