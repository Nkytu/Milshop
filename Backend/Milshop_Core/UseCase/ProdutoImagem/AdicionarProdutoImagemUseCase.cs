using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase.ProdutoImagem;

public class AdicionarProdutoImagemUseCase
{
    private readonly IProdutoImagemRepository _produtoImagemRepository;

    public AdicionarProdutoImagemUseCase(IProdutoImagemRepository produtoImagemRepository)
    {
        _produtoImagemRepository = produtoImagemRepository;
    }

    public async Task<Milshop.Db.Model.ProdutoImagem> ExecuteAsync(byte[] dados, string contentType)
    {
        var imagem = new Milshop.Db.Model.ProdutoImagem
        {
            Dados = dados,
            ContentType = contentType,
            Ativo = true
        };

        await _produtoImagemRepository.AddAsync(imagem);
        return imagem;
    }
}
