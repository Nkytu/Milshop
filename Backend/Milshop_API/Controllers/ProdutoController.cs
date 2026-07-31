using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Milshop.Api.Extensions;
using Milshop.Core.Dto.Produto;
using Milshop.Core.Dto.Shared;
using Milshop.Core.UseCase.Produto;

namespace Milshop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutoController : ControllerBase
{
    private readonly ObterTodosProdutoUseCase _obterTodos;
    private readonly ObterDestaquesProdutoUseCase _obterDestaques;
    private readonly ObterFiltrosProdutoUseCase _obterFiltros;
    private readonly ObterPorIdProdutoUseCase _obterPorId;
    private readonly ObterMeusProdutoUseCase _obterMeus;
    private readonly AdicionarProdutoUseCase _adicionar;
    private readonly AtualizarProdutoUseCase _atualizar;
    private readonly ExcluirProdutoUseCase _excluir;

    public ProdutoController(
        ObterTodosProdutoUseCase obterTodos,
        ObterDestaquesProdutoUseCase obterDestaques,
        ObterFiltrosProdutoUseCase obterFiltros,
        ObterPorIdProdutoUseCase obterPorId,
        ObterMeusProdutoUseCase obterMeus,
        AdicionarProdutoUseCase adicionar,
        AtualizarProdutoUseCase atualizar,
        ExcluirProdutoUseCase excluir)
    {
        _obterTodos = obterTodos;
        _obterDestaques = obterDestaques;
        _obterFiltros = obterFiltros;
        _obterPorId = obterPorId;
        _obterMeus = obterMeus;
        _adicionar = adicionar;
        _atualizar = atualizar;
        _excluir = excluir;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ProdutoDto>>> GetAll(
        [FromQuery] string? pesquisa,
        [FromQuery] string? categoria,
        [FromQuery] string? cidade,
        [FromQuery] string? tipo,
        [FromQuery] decimal? valorMin,
        [FromQuery] decimal? valorMax,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _obterTodos.ExecuteAsync(
            pesquisa, categoria, cidade, tipo, valorMin, valorMax, page, pageSize);
        return Ok(result);
    }

    [HttpGet("destaques")]
    public async Task<ActionResult<List<ProdutoDto>>> GetDestaques()
    {
        return Ok(await _obterDestaques.ExecuteAsync());
    }

    [HttpGet("filtros")]
    public async Task<ActionResult<FilterValuesResponse>> GetFilterValues()
    {
        return Ok(await _obterFiltros.ExecuteAsync());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProdutoDto>> GetById(Guid id)
    {
        var produto = await _obterPorId.ExecuteAsync(id);
        if (produto == null) return NotFound();
        return Ok(produto);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<ProdutoDto>> Create([FromBody] CreateProdutoRequest request)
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
            var produto = await _adicionar.ExecuteAsync(request, usuarioId);
            return CreatedAtAction(nameof(GetById), new { id = produto.Id }, produto);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("meus")]
    [Authorize]
    public async Task<ActionResult<List<ProdutoDto>>> GetMeus()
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

        return Ok(await _obterMeus.ExecuteAsync(usuarioId));
    }

    [HttpPut("{id:guid}")]
    [Authorize]
    public async Task<ActionResult<ProdutoDto>> Update(Guid id, [FromBody] CreateProdutoRequest request)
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
            var produto = await _atualizar.ExecuteAsync(id, request, usuarioId);
            return Ok(produto);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<ActionResult> Delete(Guid id)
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
            await _excluir.ExecuteAsync(id, usuarioId);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
}
