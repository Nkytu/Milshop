using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Milshop.Application.DTOs.Produto;
using Milshop.Application.DTOs.Shared;
using Milshop.Domain.Entities;
using Milshop.Infrastructure.Data;

namespace Milshop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutoController : ControllerBase
{
    private readonly MilshopDbContext _context;

    public ProdutoController(MilshopDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<Produto>>> GetAll(
        [FromQuery] string? pesquisa,
        [FromQuery] string? categoria,
        [FromQuery] string? cidade,
        [FromQuery] string? tipo,
        [FromQuery] decimal? valorMin,
        [FromQuery] decimal? valorMax,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var query = _context.Produtos.AsQueryable();

        if (!string.IsNullOrWhiteSpace(pesquisa))
            query = query.Where(p => p.Nome.Contains(pesquisa) || p.Descricao.Contains(pesquisa));

        if (!string.IsNullOrWhiteSpace(categoria))
            query = query.Where(p => p.Categoria == categoria);

        if (!string.IsNullOrWhiteSpace(cidade))
            query = query.Where(p => p.Cidade == cidade);

        if (!string.IsNullOrWhiteSpace(tipo))
            query = query.Where(p => p.Tipo == tipo);

        if (valorMin.HasValue)
            query = query.Where(p => p.Preco >= valorMin.Value);

        if (valorMax.HasValue)
            query = query.Where(p => p.Preco <= valorMax.Value);

        var total = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Produto>
        {
            Items = items,
            Total = total,
            Page = page,
            PageSize = pageSize
        };
    }

    [HttpGet("destaques")]
    public async Task<ActionResult<List<Produto>>> GetDestaques()
    {
        return await _context.Produtos
            .Where(p => p.Destaque)
            .OrderBy(p => p.Nome)
            .Take(8)
            .ToListAsync();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Produto>> GetById(Guid id)
    {
        var produto = await _context.Produtos
            .Include(p => p.Usuario)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (produto == null) return NotFound();
        return produto;
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<Produto>> Create([FromBody] CreateProdutoRequest request)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        var produto = new Produto
        {
            Nome = request.Nome,
            Descricao = request.Descricao,
            Preco = request.Preco,
            Estoque = request.Estoque,
            Categoria = request.Categoria ?? string.Empty,
            Cidade = request.Cidade ?? string.Empty,
            Tipo = request.Tipo ?? string.Empty,
            UsuarioId = userId,
            Imagens = request.Imagens
        };

        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = produto.Id }, produto);
    }

    [HttpGet("meus")]
    [Authorize]
    public async Task<ActionResult<List<Produto>>> GetMeus()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        return await _context.Produtos
            .Where(p => p.UsuarioId == userId)
            .ToListAsync();
    }

    [HttpPut("{id:guid}")]
    [Authorize]
    public async Task<ActionResult<Produto>> Update(Guid id, [FromBody] CreateProdutoRequest request)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        var produto = await _context.Produtos.FindAsync(id);
        if (produto == null) return NotFound();
        if (produto.UsuarioId == null || produto.UsuarioId != userId) return Forbid();

        produto.Nome = request.Nome;
        produto.Descricao = request.Descricao;
        produto.Preco = request.Preco;
        produto.Estoque = request.Estoque;
        produto.Categoria = request.Categoria ?? string.Empty;
        produto.Cidade = request.Cidade ?? string.Empty;
        produto.Tipo = request.Tipo ?? string.Empty;
        produto.Imagens = request.Imagens;

        await _context.SaveChangesAsync();
        return produto;
    }

    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<ActionResult> Delete(Guid id)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        var produto = await _context.Produtos.FindAsync(id);
        if (produto == null) return NotFound();
        if (produto.UsuarioId == null || produto.UsuarioId != userId) return Forbid();

        _context.Produtos.Remove(produto);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
