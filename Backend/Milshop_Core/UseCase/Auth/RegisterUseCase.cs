using Microsoft.AspNetCore.Identity;
using Milshop.Core.Dto.Auth;
using Milshop.Core.Security;
using Milshop.Db.Model;

namespace Milshop.Core.UseCase.Auth;

public class RegisterUseCase
{
    private readonly UserManager<Milshop.Db.Model.Usuario> _userManager;
    private readonly IJwtService _jwtService;

    public RegisterUseCase(UserManager<Milshop.Db.Model.Usuario> userManager, IJwtService jwtService)
    {
        _userManager = userManager;
        _jwtService = jwtService;
    }

    public async Task<AuthResponse> ExecuteAsync(RegisterRequest request)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser != null)
            throw new InvalidOperationException("Email já cadastrado");

        var usuario = new Milshop.Db.Model.Usuario
        {
            UserName = request.UserName,
            Email = request.Email,
            NomeUsuario = request.NomeUsuario,
            CPF = request.CPF,
            DataNascimento = request.DataNascimento ?? string.Empty,
            Sexo = request.Sexo ?? string.Empty,
            Telefone = request.Telefone,
            CEP = request.CEP,
            Rua = request.Rua,
            NumeroResidencia = request.NumeroResidencia,
            Bairro = request.Bairro,
            Complemento = request.Complemento,
            Ativo = true
        };

        var result = await _userManager.CreateAsync(usuario);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException(errors);
        }

        var jwt = await _jwtService.GenerateTokenAsync(usuario);
        return new AuthResponse(jwt, usuario.Email!, usuario.NomeUsuario);
    }
}
