using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Milshop.Api.Extensions;
using Milshop.Core.Dto;
using Milshop.Core.Services.Interface;

namespace Milshop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsuarioController : ControllerBase
{
    private readonly IInformaPerfilUsuarioUseCase _informaPerfil;
    private readonly IAtualizarPerfilUsuarioUseCase _atualizarPerfil;
    private readonly IRemoveUsuarioUseCase _remover;

    public UsuarioController(
        IInformaPerfilUsuarioUseCase informaPerfil,
        IAtualizarPerfilUsuarioUseCase atualizarPerfil,
        IRemoveUsuarioUseCase remover)
    {
        _informaPerfil = informaPerfil;
        _atualizarPerfil = atualizarPerfil;
        _remover = remover;
    }

    [HttpGet("me")]
    public async Task<ActionResult<UsuarioDto>> GetProfile()
    {
        int usuarioId;
        try
        {
            usuarioId = User.GetUsuarioId();
        }
        catch (InvalidOperationException)
        {
            return Unauthorized();
        }

        try
        {
            var result = await _informaPerfil.ExecutarAsync(usuarioId);
            return Ok(result);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPut("me")]
    public async Task<ActionResult<UsuarioDto>> UpdateProfile([FromBody] CadastrarUsuarioDto dto)
    {
        int usuarioId;
        try
        {
            usuarioId = User.GetUsuarioId();
        }
        catch (InvalidOperationException)
        {
            return Unauthorized();
        }

        try
        {
            var result = await _atualizarPerfil.ExecutarAsync(usuarioId, dto);
            return Ok(result);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("me")]
    public async Task<ActionResult> DeleteAccount()
    {
        int usuarioId;
        try
        {
            usuarioId = User.GetUsuarioId();
        }
        catch (InvalidOperationException)
        {
            return Unauthorized();
        }

        var removido = await _remover.ExecutarAsync(usuarioId);
        if (!removido) return NotFound();

        return NoContent();
    }
}
