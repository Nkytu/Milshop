using Microsoft.AspNetCore.Identity;
using Milshop.Core.Converters;
using Milshop.Core.Dto.Usuario;

namespace Milshop.Core.UseCase.Usuario;

public class ObterPorIdUsuarioUseCase
{
    private readonly UserManager<Milshop.Db.Model.Usuario> _userManager;

    public ObterPorIdUsuarioUseCase(UserManager<Milshop.Db.Model.Usuario> userManager)
    {
        _userManager = userManager;
    }

    public async Task<UsuarioDto> ExecuteAsync(string id)
    {
        var usuario = await _userManager.FindByIdAsync(id);
        if (usuario == null)
            throw new KeyNotFoundException("Usuário não encontrado");

        return UsuarioConverter.ToDto(usuario);
    }
}
