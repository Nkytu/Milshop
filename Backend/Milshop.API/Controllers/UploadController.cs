using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Milshop.Domain.Entities;
using Milshop.Infrastructure.Data;

namespace Milshop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UploadController : ControllerBase
{
    private readonly MilshopDbContext _context;

    private static readonly string[] ContentTypes = ["image/jpeg", "image/png", "image/webp"];
    private static readonly string[] Extensions = [".jpg", ".jpeg", ".png", ".webp"];
    private const long MaxSize = 5 * 1024 * 1024;

    public UploadController(MilshopDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<List<string>>> Upload(List<IFormFile> files)
    {
        if (files.Count == 0 || files.Count > 5)
            return BadRequest(new { message = "Envie de 1 a 5 imagens." });

        var ids = new List<string>();

        foreach (var file in files)
        {
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!Extensions.Contains(ext))
                return BadRequest(new { message = $"Formato '{ext}' não suportado. Use: jpg, jpeg, png, webp." });

            if (file.Length > MaxSize)
                return BadRequest(new { message = $"Arquivo '{file.FileName}' excede 5MB." });

            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);

            var imagem = new ProdutoImagem
            {
                Dados = memoryStream.ToArray(),
                ContentType = file.ContentType
            };

            _context.ProdutoImagens.Add(imagem);
            await _context.SaveChangesAsync();

            ids.Add(imagem.Id.ToString());
        }

        return Ok(ids);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult> Get(Guid id)
    {
        var imagem = await _context.ProdutoImagens.FindAsync(id);
        if (imagem == null) return NotFound();

        return File(imagem.Dados, imagem.ContentType);
    }
}
