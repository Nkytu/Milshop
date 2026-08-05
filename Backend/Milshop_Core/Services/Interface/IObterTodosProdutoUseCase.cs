using Milshop.Core.Dto;

namespace Milshop.Core.Services.Interface;

public interface IObterTodosProdutoUseCase
{
    Task<PaginacaoDto<ProdutoDto>> ExecutarAsync(
        string? pesquisa, string? categoria, string? cidade, string? tipo,
        decimal? valorMin, decimal? valorMax, int page, int pageSize);
}
