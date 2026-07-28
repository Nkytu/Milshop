using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Milshop.Application.DTOs.Auth;
using Milshop.Application.Interfaces;
using Milshop.Domain.Entities;

namespace Milshop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<Usuario> _userManager;
    private readonly IConfiguration _configuration;
    private readonly ITokenService _tokenService;
    private readonly IEmailService _emailService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        UserManager<Usuario> userManager,
        IConfiguration configuration,
        ITokenService tokenService,
        IEmailService emailService,
        ILogger<AuthController> logger)
    {
        _userManager = userManager;
        _configuration = configuration;
        _tokenService = tokenService;
        _emailService = emailService;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser != null)
            return BadRequest(new { message = "Email já cadastrado" });

        var usuario = new Usuario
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
            Complemento = request.Complemento
        };

        var result = await _userManager.CreateAsync(usuario);
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        var jwt = await GenerateJwt(usuario);
        return Ok(new AuthResponse(jwt, usuario.Email!, usuario.NomeUsuario));
    }

    [HttpPost("send-token")]
    public async Task<ActionResult> SendToken([FromBody] SendTokenRequest request)
    {
        var usuario = await _userManager.FindByEmailAsync(request.Email);
        if (usuario == null)
            return BadRequest(new { message = "Email não encontrado" });

        var token = _tokenService.GenerateToken(request.Email);
        try
        {
            await _emailService.SendAsync(
                request.Email,
                "Seu código de acesso - Milshop",
                $"Seu código de acesso é: {token}\n\nEle expira em 15 minutos."
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Falha ao enviar email para {Email}", request.Email);
            return StatusCode(500, new { message = "Erro ao enviar email. Verifique as configurações SMTP." });
        }

        return Ok(new { message = "Código enviado para o email" });
    }

    [HttpPost("login-with-token")]
    public async Task<ActionResult<AuthResponse>> LoginWithToken([FromBody] LoginWithTokenRequest request)
    {
        var usuario = await _userManager.FindByEmailAsync(request.Email);
        if (usuario == null)
            return BadRequest(new { message = "Email não encontrado" });

        if (!_tokenService.ValidateToken(request.Email, request.Token))
            return Unauthorized(new { message = "Código inválido ou expirado" });

        var jwt = await GenerateJwt(usuario);
        return Ok(new AuthResponse(jwt, usuario.Email!, usuario.NomeUsuario));
    }

    private async Task<string> GenerateJwt(Usuario usuario)
    {
        var jwtKey = _configuration["Jwt:Key"]!;
        var jwtIssuer = _configuration["Jwt:Issuer"]!;
        var jwtAudience = _configuration["Jwt:Audience"]!;
        var expireMinutes = int.Parse(_configuration["Jwt:ExpireMinutes"] ?? "60");

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id),
            new(ClaimTypes.Email, usuario.Email!),
            new(ClaimTypes.Name, usuario.NomeUsuario)
        };

        var roles = await _userManager.GetRolesAsync(usuario);
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expireMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
