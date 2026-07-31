using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase.Favorito;

public class AdicionarFavoritoUseCase
{
    private readonly IFavoritoRepository _favoritoRepository;
    private readonly IProdutoRepository _produtoRepository;

    public AdicionarFavoritoUseCase(IFavoritoRepository favoritoRepository, IProdutoRepository produtoRepository)
    {
        _favoritoRepository = favoritoRepository;
        _produtoRepository = produtoRepository;
    }

    public async Task ExecuteAsync(string usuarioId, Guid produtoId)
    {
        var produto = await _produtoRepository.GetByIdAsync(produtoId);
        if (produto == null)
            throw new KeyNotFoundException("Produto não encontrado");

        var exists = await _favoritoRepository.ExistsAsync(usuarioId, produtoId);
        if (exists) return;

        var favorito = new Milshop.Db.Model.Favorito
        {
            UsuarioId = usuarioId,
            ProdutoId = produtoId,
            Ativo = true
        };

        await _favoritoRepository.AddAsync(favorito);
    }
}
