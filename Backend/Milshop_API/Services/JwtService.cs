using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Milshop.Core.Services.Interface;
using Milshop.Db.Model;

namespace Milshop.Api.Services;

public class JwtService : IJwtService
{
    private readonly JwtSettings _settings;
    private readonly UserManager<Usuario> _userManager;

    public JwtService(JwtSettings settings, UserManager<Usuario> userManager)
    {
        _settings = settings;
        _userManager = userManager;
    }

    public async Task<string> GenerateTokenAsync(Usuario usuario)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id),
            new(ClaimTypes.Email, usuario.Email!),
            new(ClaimTypes.Name, usuario.NomeUsuario)
        };

        var roles = await _userManager.GetRolesAsync(usuario);
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_settings.ExpireMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
