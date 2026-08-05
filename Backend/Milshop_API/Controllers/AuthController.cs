using Microsoft.AspNetCore.Mvc;
using Milshop.Core.Dto;
using Milshop.Core.Services.Interface;

namespace Milshop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ICadastrarUsuarioUseCase _cadastro;
    private readonly IEnviaTokenUseCase _enviaToken;
    private readonly ILoginComTokenUseCase _login;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        ICadastrarUsuarioUseCase cadastro,
        IEnviaTokenUseCase enviaToken,
        ILoginComTokenUseCase login,
        ILogger<AuthController> logger)
    {
        _cadastro = cadastro;
        _enviaToken = enviaToken;
        _login = login;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register([FromBody] CadastrarUsuarioDto dto)
    {
        try
        {
            var result = await _cadastro.ExecutarAsync(dto);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("send-token")]
    public async Task<ActionResult> SendToken([FromBody] EnviaTokenDto dto)
    {
        try
        {
            await _enviaToken.ExecutarAsync(dto.Email);
            return Ok(new { message = "Código enviado para o email" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Falha ao enviar email para {Email}", dto.Email);
            return StatusCode(500, new { message = "Erro ao enviar email. Verifique as configurações SMTP." });
        }
    }

    [HttpPost("login-with-token")]
    public async Task<ActionResult<AuthResponseDto>> LoginWithToken([FromBody] LoginComTokenDto dto)
    {
        try
        {
            var result = await _login.ExecutarAsync(dto);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }
}
