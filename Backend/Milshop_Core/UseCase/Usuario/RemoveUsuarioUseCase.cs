using Microsoft.AspNetCore.Identity;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase.Usuario;

public class RemoveUsuarioUseCase
{
    private readonly UserManager<Milshop.Db.Model.Usuario> _userManager;
    private readonly IProdutoRepository _produtoRepository;

    public RemoveUsuarioUseCase(
        UserManager<Milshop.Db.Model.Usuario> userManager,
        IProdutoRepository produtoRepository)
    {
        _userManager = userManager;
        _produtoRepository = produtoRepository;
    }

    public async Task<bool> ExecuteAsync(string id)
    {
        var usuario = await _userManager.FindByIdAsync(id);
        if (usuario == null)
        {
            return false;
        }

        await _produtoRepository.DeleteByUsuarioIdAsync(id);

        var result = await _userManager.DeleteAsync(usuario);
        return result.Succeeded;
    }
}