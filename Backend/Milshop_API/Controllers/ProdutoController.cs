using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Milshop.Api.Extensions;
using Milshop.Core.Dto;
using Milshop.Core.Services.Interface;

namespace Milshop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutoController : ControllerBase
{
    private readonly IObterTodosProdutoUseCase _obterTodos;
    private readonly IObterDestaquesProdutoUseCase _obterDestaques;
    private readonly IObterFiltrosProdutoUseCase _obterFiltros;
    private readonly IObterPorIdProdutoUseCase _obterPorId;
    private readonly IObterMeusProdutoUseCase _obterMeus;
    private readonly IAdicionarProdutoUseCase _adicionar;
    private readonly IAtualizarProdutoUseCase _atualizar;
    private readonly IExcluirProdutoUseCase _excluir;

    public ProdutoController(
        IObterTodosProdutoUseCase obterTodos,
        IObterDestaquesProdutoUseCase obterDestaques,
        IObterFiltrosProdutoUseCase obterFiltros,
        IObterPorIdProdutoUseCase obterPorId,
        IObterMeusProdutoUseCase obterMeus,
        IAdicionarProdutoUseCase adicionar,
        IAtualizarProdutoUseCase atualizar,
        IExcluirProdutoUseCase excluir)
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
    public async Task<ActionResult<PaginacaoDto<ProdutoDto>>> GetAll(
        [FromQuery] string? pesquisa,
        [FromQuery] string? categoria,
        [FromQuery] string? cidade,
        [FromQuery] string? tipo,
        [FromQuery] decimal? valorMin,
        [FromQuery] decimal? valorMax,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _obterTodos.ExecutarAsync(
            pesquisa, categoria, cidade, tipo, valorMin, valorMax, page, pageSize);
        return Ok(result);
    }

    [HttpGet("destaques")]
    public async Task<ActionResult<List<ProdutoDto>>> GetDestaques()
    {
        return Ok(await _obterDestaques.ExecutarAsync());
    }

    [HttpGet("filtros")]
    public async Task<ActionResult<FiltroPesquisarDto>> GetFilterValues()
    {
        return Ok(await _obterFiltros.ExecutarAsync());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProdutoDto>> GetById(Guid id)
    {
        var produto = await _obterPorId.ExecutarAsync(id);
        if (produto == null) return NotFound();
        return Ok(produto);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<ProdutoDto>> Create([FromBody] CriarProdutoDto dto)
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
            var produto = await _adicionar.ExecutarAsync(dto, usuarioId);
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
        int usuarioId;
        try
        {
            usuarioId = User.GetUsuarioId();
        }
        catch (InvalidOperationException)
        {
            return Unauthorized();
        }

        return Ok(await _obterMeus.ExecutarAsync(usuarioId));
    }

    [HttpPut("{id:guid}")]
    [Authorize]
    public async Task<ActionResult<ProdutoDto>> Update(Guid id, [FromBody] CriarProdutoDto dto)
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
            var produto = await _atualizar.ExecutarAsync(id, dto, usuarioId);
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
            await _excluir.ExecutarAsync(id, usuarioId);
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
