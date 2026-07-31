using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Milshop.Api.Extensions;
using Milshop.Core.Dto.Usuario;
using Milshop.Core.UseCase.Usuario;

namespace Milshop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsuarioController : ControllerBase
{
    private readonly ObterPerfilUsuarioUseCase _obterPerfil;
    private readonly AtualizarPerfilUsuarioUseCase _atualizarPerfil;
    private readonly ObterTodosUsuarioUseCase _obterTodos;
    private readonly ObterPorIdUsuarioUseCase _obterPorId;

    public UsuarioController(
        ObterPerfilUsuarioUseCase obterPerfil,
        AtualizarPerfilUsuarioUseCase atualizarPerfil,
        ObterTodosUsuarioUseCase obterTodos,
        ObterPorIdUsuarioUseCase obterPorId)
    {
        _obterPerfil = obterPerfil;
        _atualizarPerfil = atualizarPerfil;
        _obterTodos = obterTodos;
        _obterPorId = obterPorId;
    }

    [HttpGet("me")]
    public async Task<ActionResult<UsuarioDto>> GetProfile()
    {
        string usuarioId;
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
            var result = await _obterPerfil.ExecuteAsync(usuarioId);
            return Ok(result);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPut("me")]
    public async Task<ActionResult<UsuarioDto>> UpdateProfile([FromBody] UsuarioUpdateRequest request)
    {
        string usuarioId;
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
            var result = await _atualizarPerfil.ExecuteAsync(usuarioId, request);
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

    [HttpGet]
    public async Task<ActionResult<List<UsuarioDto>>> GetAll()
    {
        return Ok(await _obterTodos.ExecuteAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UsuarioDto>> GetById(string id)
    {
        try
        {
            var result = await _obterPorId.ExecuteAsync(id);
            return Ok(result);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
