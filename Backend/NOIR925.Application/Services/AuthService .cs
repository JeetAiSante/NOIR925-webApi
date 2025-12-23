using NOIR925.Application.DTOs;
using NOIR925.Application.Interfaces;
using NOIR925.Application.Services.IServices;
using NOIR925.Domain.Entities;

namespace NOIR925.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;

        public AuthService(IUserRepository userRepository, IJwtService jwtService)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
        }

        public async Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto)
        {
            var user = await _userRepository.GetByUsernameAsync(dto.Username);
            if (user == null)
                return ApiResponse<AuthResponseDto>.ErrorResponse("Invalid username or password");

            // Hash the provided password and compare
            var hashedPassword = HashPassword(dto.Password);
            if (user.PasswordHash != hashedPassword)
                return ApiResponse<AuthResponseDto>.ErrorResponse("Invalid username or password");

            if (!user.IsActive)
                return ApiResponse<AuthResponseDto>.ErrorResponse("Account is deactivated");

            var token = _jwtService.GenerateToken(user);
            var expiresAt = DateTime.UtcNow.AddHours(24);

            var response = new AuthResponseDto
            {
                Token = token,
                User = MapToUserDto(user),
                ExpiresAt = expiresAt
            };

            return ApiResponse<AuthResponseDto>.SuccessResponse(response, "Login successful");
        }

        public async Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterDto dto)
        {
            var exists = await _userRepository.ExistsAsync(dto.Username);
            if (exists)
                return ApiResponse<AuthResponseDto>.ErrorResponse("Username already exists");

            var user = new User
            {
                Username = dto.Username,
                PasswordHash = HashPassword(dto.Password),
                PhoneNumber = dto.PhoneNumber,
                RoleId = 2, // Default to User role
                IsActive = true,
                IsEmailVerified = false
            };

            var created = await _userRepository.AddAsync(user);
            var token = _jwtService.GenerateToken(created);
            var expiresAt = DateTime.UtcNow.AddHours(24);

            var response = new AuthResponseDto
            {
                Token = token,
                User = MapToUserDto(created),
                ExpiresAt = expiresAt
            };

            return ApiResponse<AuthResponseDto>.SuccessResponse(response, "Registration successful");
        }

        public async Task<ApiResponse<UserDto>> GetUserByIdAsync(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return ApiResponse<UserDto>.ErrorResponse("User not found");

            return ApiResponse<UserDto>.SuccessResponse(MapToUserDto(user));
        }

        private static string HashPassword(string password)
        {
            using var sha512 = System.Security.Cryptography.SHA512.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(password);
            var hash = sha512.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        private static UserDto MapToUserDto(User user)
        {
            return new UserDto
            {
                UserId = user.UserId,
                Username = user.Username,
                PhoneNumber = user.PhoneNumber,
                RoleName = user.Role?.RoleName ?? "User",
                IsActive = user.IsActive,
                IsEmailVerified = user.IsEmailVerified
            };
        }
    }
}
