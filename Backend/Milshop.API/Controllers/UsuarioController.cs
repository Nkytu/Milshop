using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Milshop.API.Data;
using Milshop.API.Entities;

namespace Milshop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsuarioController : ControllerBase
{
    private readonly UserManager<Usuario> _userManager;
    private readonly MilshopDbContext _context;

    public UsuarioController(UserManager<Usuario> userManager, MilshopDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    public record UsuarioResponse(
        string Id,
        string Email,
        string User,
        string NomeUsuario,
        string CPF,
        string DataNascimento,
        string Sexo,
        string Telefone,
        string ContatoOpcional,
        string CEP,
        string Rua,
        string NumeroResidencia,
        string Bairro,
        string Complemento);

    public record UsuarioUpdateRequest(
        string NomeUsuario,
        string User,
        string CPF,
        string DataNascimento,
        string Sexo,
        string Telefone,
        string ContatoOpcional,
        string CEP,
        string Rua,
        string NumeroResidencia,
        string Bairro,
        string Complemento);

    [HttpGet("me")]
    public async Task<ActionResult<UsuarioResponse>> GetProfile()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return Unauthorized();

        var usuario = await _userManager.FindByIdAsync(userId);
        if (usuario == null)
            return NotFound();

        return Ok(MapToResponse(usuario));
    }

    [HttpPut("me")]
    public async Task<ActionResult<UsuarioResponse>> UpdateProfile([FromBody] UsuarioUpdateRequest request)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return Unauthorized();

        var usuario = await _userManager.FindByIdAsync(userId);
        if (usuario == null)
            return NotFound();

        usuario.NomeUsuario = request.NomeUsuario;
        usuario.CPF = request.CPF;
        usuario.DataNascimento = request.DataNascimento;
        usuario.Sexo = request.Sexo;
        usuario.Telefone = request.Telefone;
        usuario.ContatoOpcional = request.ContatoOpcional;
        usuario.CEP = request.CEP;
        usuario.Rua = request.Rua;
        usuario.NumeroResidencia = request.NumeroResidencia;
        usuario.Bairro = request.Bairro;
        usuario.Complemento = request.Complemento;

        var result = await _userManager.UpdateAsync(usuario);
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok(MapToResponse(usuario));
    }

    [HttpGet]
    public async Task<ActionResult<List<UsuarioResponse>>> GetAll()
    {
        var usuarios = await _context.Users.ToListAsync();
        return Ok(usuarios.Select(MapToResponse).ToList());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UsuarioResponse>> GetById(string id)
    {
        var usuario = await _userManager.FindByIdAsync(id);
        if (usuario == null)
            return NotFound();

        return Ok(MapToResponse(usuario));
    }

    private static UsuarioResponse MapToResponse(Usuario u)
    {
        return new UsuarioResponse(
            u.Id, u.Email ?? "", u.User, u.NomeUsuario, u.CPF, u.DataNascimento,
            u.Sexo, u.Telefone, u.ContatoOpcional, u.CEP, u.Rua,
            u.NumeroResidencia, u.Bairro, u.Complemento);
    }
}