using Milshop.Core.Dto;

namespace Milshop.Core.Services.Interface;

public interface ILoginComTokenUseCase
{
    Task<AuthResponseDto> ExecutarAsync(LoginComTokenDto dto);
}
