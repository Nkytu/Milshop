using Milshop.Core.Dto;

namespace Milshop.Core.Services.Interface;

public interface IObterFiltrosProdutoUseCase
{
    Task<FiltroPesquisarDto> ExecutarAsync();
}
