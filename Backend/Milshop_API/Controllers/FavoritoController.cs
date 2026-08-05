using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Milshop.Api.Extensions;
using Milshop.Core.Dto;
using Milshop.Core.Services.Interface;

namespace Milshop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FavoritoController : ControllerBase
{
    private readonly IObterFavoritosUseCase _obterFavoritos;
    private readonly IVerificarFavoritoUseCase _verificar;
    private readonly IAdicionarFavoritoUseCase _adicionar;
    private readonly IRemoverFavoritoUseCase _remover;

    public FavoritoController(
        IObterFavoritosUseCase obterFavoritos,
        IVerificarFavoritoUseCase verificar,
        IAdicionarFavoritoUseCase adicionar,
        IRemoverFavoritoUseCase remover)
    {
        _obterFavoritos = obterFavoritos;
        _verificar = verificar;
        _adicionar = adicionar;
        _remover = remover;
    }

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<List<ProdutoDto>>> GetFavoritos()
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

        return Ok(await _obterFavoritos.ExecutarAsync(usuarioId));
    }

    [HttpGet("{produtoId:guid}")]
    [Authorize]
    public async Task<ActionResult<object>> CheckFavorito(Guid produtoId)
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

        var favoritado = await _verificar.ExecutarAsync(usuarioId, produtoId);
        return new { favoritado };
    }

    [HttpPost("{produtoId:guid}")]
    [Authorize]
    public async Task<ActionResult> AddFavorito(Guid produtoId)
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
            await _adicionar.ExecutarAsync(usuarioId, produtoId);
            return Created();
        }
        catch (KeyNotFoundException)
        {
            return NotFound("Produto não encontrado");
        }
    }

    [HttpDelete("{produtoId:guid}")]
    [Authorize]
    public async Task<ActionResult> RemoveFavorito(Guid produtoId)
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

        await _remover.ExecutarAsync(usuarioId, produtoId);
        return NoContent();
    }
}
