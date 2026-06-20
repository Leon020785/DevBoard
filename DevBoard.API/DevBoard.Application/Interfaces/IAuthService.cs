using DevBoard.Application.DTOs;
namespace DevBoard.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto> LoginAsync(LoginDto login);
        Task<AuthResponseDto> RefreshTokenAsync(string RefreshToken);
    }
}
