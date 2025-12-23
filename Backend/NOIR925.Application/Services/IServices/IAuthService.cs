using NOIR925.Application.DTOs;

namespace NOIR925.Application.Services.IServices
{
    public interface IAuthService
    {
        Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto);
        Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterDto dto);
        Task<ApiResponse<UserDto>> GetUserByIdAsync(int userId);
    }
}
