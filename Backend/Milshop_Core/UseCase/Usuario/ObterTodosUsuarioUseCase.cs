using Microsoft.AspNetCore.Identity;
using Milshop.Core.Converters;
using Milshop.Core.Dto.Usuario;

namespace Milshop.Core.UseCase.Usuario;

public class ObterTodosUsuarioUseCase
{
    private readonly UserManager<Milshop.Db.Model.Usuario> _userManager;

    public ObterTodosUsuarioUseCase(UserManager<Milshop.Db.Model.Usuario> userManager)
    {
        _userManager = userManager;
    }

    public async Task<List<UsuarioDto>> ExecuteAsync()
    {
        var usuarios = _userManager.Users.ToList();
        return UsuarioConverter.ToDto(usuarios).ToList();
    }
}
