using Microsoft.AspNetCore.Identity;
using Milshop.Core.Converters;
using Milshop.Core.Dto.Usuario;

namespace Milshop.Core.UseCase.Usuario;

public class AtualizarPerfilUsuarioUseCase
{
    private readonly UserManager<Milshop.Db.Model.Usuario> _userManager;

    public AtualizarPerfilUsuarioUseCase(UserManager<Milshop.Db.Model.Usuario> userManager)
    {
        _userManager = userManager;
    }

    public async Task<UsuarioDto> ExecuteAsync(string usuarioId, UsuarioUpdateRequest request)
    {
        var usuario = await _userManager.FindByIdAsync(usuarioId);
        if (usuario == null)
            throw new KeyNotFoundException("Usuário não encontrado");

        UsuarioConverter.ApplyUpdate(usuario, request);

        var result = await _userManager.UpdateAsync(usuario);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException(errors);
        }

        return UsuarioConverter.ToDto(usuario);
    }
}
