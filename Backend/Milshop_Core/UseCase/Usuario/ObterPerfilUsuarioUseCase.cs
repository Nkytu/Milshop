using Microsoft.AspNetCore.Identity;
using Milshop.Core.Converters;
using Milshop.Core.Dto.Usuario;

namespace Milshop.Core.UseCase.Usuario;

public class ObterPerfilUsuarioUseCase
{
    private readonly UserManager<Milshop.Db.Model.Usuario> _userManager;

    public ObterPerfilUsuarioUseCase(UserManager<Milshop.Db.Model.Usuario> userManager)
    {
        _userManager = userManager;
    }

    public async Task<UsuarioDto> ExecuteAsync(string usuarioId)
    {
        var usuario = await _userManager.FindByIdAsync(usuarioId);
        if (usuario == null)
            throw new KeyNotFoundException("Usuário não encontrado");

        return UsuarioConverter.ToDto(usuario);
    }
}
