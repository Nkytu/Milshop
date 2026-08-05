using Milshop.Core.Services.Interface;
using Milshop.Db.Model;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase;

public class AdicionarFavoritoUseCase : IAdicionarFavoritoUseCase
{
    private readonly IFavoritoRepository _favoritoRepository;
    private readonly IProdutoRepository _produtoRepository;

    public AdicionarFavoritoUseCase(IFavoritoRepository favoritoRepository, IProdutoRepository produtoRepository)
    {
        _favoritoRepository = favoritoRepository;
        _produtoRepository = produtoRepository;
    }

    public async Task ExecutarAsync(int usuarioId, Guid produtoId)
    {
        var produto = await _produtoRepository.ObterPorIdAsync(produtoId);
        if (produto == null)
            throw new KeyNotFoundException("Produto não encontrado.");

        var exists = await _favoritoRepository.ExisteAsync(usuarioId, produtoId);
        if (exists) return;

        var favorito = new Favorito
        {
            UsuarioId = usuarioId,
            ProdutoId = produtoId,
            Ativo = true
        };

        await _favoritoRepository.AdicionarAsync(favorito);
    }
}
