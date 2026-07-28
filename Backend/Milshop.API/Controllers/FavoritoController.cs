using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Milshop.Domain.Entities;
using Milshop.Infrastructure.Data;

namespace Milshop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FavoritoController : ControllerBase
{
    private readonly MilshopDbContext _context;

    public FavoritoController(MilshopDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<List<Produto>>> GetFavoritos()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        var favoritos = await _context.Favoritos
            .Where(f => f.UsuarioId == userId)
            .Include(f => f.Produto)
            .Select(f => f.Produto)
            .ToListAsync();

        return favoritos;
    }

    [HttpGet("{produtoId:guid}")]
    [Authorize]
    public async Task<ActionResult<object>> CheckFavorito(Guid produtoId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        var favoritado = await _context.Favoritos
            .AnyAsync(f => f.UsuarioId == userId && f.ProdutoId == produtoId);

        return new { favoritado };
    }

    [HttpPost("{produtoId:guid}")]
    [Authorize]
    public async Task<ActionResult> AddFavorito(Guid produtoId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        var produto = await _context.Produtos.FindAsync(produtoId);
        if (produto == null) return NotFound("Produto não encontrado");

        var existente = await _context.Favoritos
            .AnyAsync(f => f.UsuarioId == userId && f.ProdutoId == produtoId);

        if (existente) return NoContent();

        var favorito = new Favorito
        {
            UsuarioId = userId,
            ProdutoId = produtoId
        };

        _context.Favoritos.Add(favorito);
        await _context.SaveChangesAsync();

        return Created();
    }

    [HttpDelete("{produtoId:guid}")]
    [Authorize]
    public async Task<ActionResult> RemoveFavorito(Guid produtoId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        var favorito = await _context.Favoritos
            .FirstOrDefaultAsync(f => f.UsuarioId == userId && f.ProdutoId == produtoId);

        if (favorito == null) return NoContent();

        _context.Favoritos.Remove(favorito);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
