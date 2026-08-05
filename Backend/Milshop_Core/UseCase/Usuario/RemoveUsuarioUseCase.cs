using Milshop.Core.Services.Interface;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase;

public class RemoveUsuarioUseCase : IRemoveUsuarioUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IProdutoRepository _produtoRepository;

    public RemoveUsuarioUseCase(IUsuarioRepository usuarioRepository, IProdutoRepository produtoRepository)
    {
        _usuarioRepository = usuarioRepository;
        _produtoRepository = produtoRepository;
    }

    public async Task<bool> ExecutarAsync(int id)
    {
        var usuario = await _usuarioRepository.ObterPorIdAsync(id);
        if (usuario == null)
        {
            return false;
        }

        await _produtoRepository.ExcluirPorUsuarioIdAsync(id);
        await _usuarioRepository.ExcluirAsync(id);

        return true;
    }
}
