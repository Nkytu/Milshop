using Microsoft.AspNetCore.Mvc;
using Milshop.Core.Dto.Auth;
using Milshop.Core.UseCase.Auth;

namespace Milshop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly RegisterUseCase _register;
    private readonly SendTokenUseCase _sendToken;
    private readonly LoginWithTokenUseCase _login;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        RegisterUseCase register,
        SendTokenUseCase sendToken,
        LoginWithTokenUseCase login,
        ILogger<AuthController> logger)
    {
        _register = register;
        _sendToken = sendToken;
        _login = login;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request)
    {
        try
        {
            var result = await _register.ExecuteAsync(request);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("send-token")]
    public async Task<ActionResult> SendToken([FromBody] SendTokenRequest request)
    {
        try
        {
            await _sendToken.ExecuteAsync(request);
            return Ok(new { message = "Código enviado para o email" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Falha ao enviar email para {Email}", request.Email);
            return StatusCode(500, new { message = "Erro ao enviar email. Verifique as configurações SMTP." });
        }
    }

    [HttpPost("login-with-token")]
    public async Task<ActionResult<AuthResponse>> LoginWithToken([FromBody] LoginWithTokenRequest request)
    {
        try
        {
            var result = await _login.ExecuteAsync(request);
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
