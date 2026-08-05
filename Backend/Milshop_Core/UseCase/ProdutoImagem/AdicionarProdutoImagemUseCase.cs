using Milshop.Core.Services.Interface;
using Milshop.Db.Model;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase;

public class AdicionarProdutoImagemUseCase : IAdicionarProdutoImagemUseCase
{
    private readonly IProdutoImagemRepository _produtoImagemRepository;

    public AdicionarProdutoImagemUseCase(IProdutoImagemRepository produtoImagemRepository)
    {
        _produtoImagemRepository = produtoImagemRepository;
    }

    public async Task<ProdutoImagem> ExecutarAsync(byte[] dados, string contentType)
    {
        var imagem = new ProdutoImagem
        {
            Dados = dados,
            ContentType = contentType,
            Ativo = true
        };

        await _produtoImagemRepository.AdicionarAsync(imagem);
        return imagem;
    }
}
