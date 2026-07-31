using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Milshop.Api.Extensions;
using Milshop.Core.Dto.Produto;
using Milshop.Core.UseCase.Favorito;

namespace Milshop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FavoritoController : ControllerBase
{
    private readonly ObterFavoritosUseCase _obterFavoritos;
    private readonly VerificarFavoritoUseCase _verificar;
    private readonly AdicionarFavoritoUseCase _adicionar;
    private readonly RemoverFavoritoUseCase _remover;

    public FavoritoController(
        ObterFavoritosUseCase obterFavoritos,
        VerificarFavoritoUseCase verificar,
        AdicionarFavoritoUseCase adicionar,
        RemoverFavoritoUseCase remover)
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
        string usuarioId;
        try
        {
            usuarioId = User.GetUsuarioId();
        }
        catch (InvalidOperationException)
        {
            return Unauthorized();
        }

        return Ok(await _obterFavoritos.ExecuteAsync(usuarioId));
    }

    [HttpGet("{produtoId:guid}")]
    [Authorize]
    public async Task<ActionResult<object>> CheckFavorito(Guid produtoId)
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

        var favoritado = await _verificar.ExecuteAsync(usuarioId, produtoId);
        return new { favoritado };
    }

    [HttpPost("{produtoId:guid}")]
    [Authorize]
    public async Task<ActionResult> AddFavorito(Guid produtoId)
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
            await _adicionar.ExecuteAsync(usuarioId, produtoId);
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
        string usuarioId;
        try
        {
            usuarioId = User.GetUsuarioId();
        }
        catch (InvalidOperationException)
        {
            return Unauthorized();
        }

        await _remover.ExecuteAsync(usuarioId, produtoId);
        return NoContent();
    }
}
