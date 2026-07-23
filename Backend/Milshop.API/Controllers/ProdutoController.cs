using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Milshop.API.Data;
using Milshop.API.Entities;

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
    public async Task<ActionResult<List<Produto>>> GetAll()
    {
        return await _context.Produtos.ToListAsync();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Produto>> GetById(Guid id)
    {
        var produto = await _context.Produtos.FindAsync(id);
        if (produto == null) return NotFound();
        return produto;
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<Produto>> Create([FromBody] CreateProdutoRequest request)
    {
        var produto = new Produto
        {
            Nome = request.Nome,
            Descricao = request.Descricao,
            Preco = request.Preco,
            Estoque = request.Estoque
        };

        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = produto.Id }, produto);
    }

    [HttpPut("{id:guid}")]
    [Authorize]
    public async Task<ActionResult<Produto>> Update(Guid id, [FromBody] CreateProdutoRequest request)
    {
        var produto = await _context.Produtos.FindAsync(id);
        if (produto == null) return NotFound();

        produto.Nome = request.Nome;
        produto.Descricao = request.Descricao;
        produto.Preco = request.Preco;
        produto.Estoque = request.Estoque;

        await _context.SaveChangesAsync();
        return produto;
    }

    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<ActionResult> Delete(Guid id)
    {
        var produto = await _context.Produtos.FindAsync(id);
        if (produto == null) return NotFound();

        _context.Produtos.Remove(produto);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    public record CreateProdutoRequest(string Nome, string Descricao, decimal Preco, int Estoque);
}
