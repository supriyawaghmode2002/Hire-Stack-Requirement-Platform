using ERPEmployeeAPI.DTOs;

namespace ERPEmployeeAPI.Services.Interfaces
{
    public interface IUserService
    {
        Task<string> RegisterAsync(RegisterDto dto);
        Task<LoginTokenResponseDto> LoginAsync(LoginDto dto);
    }
}
