using NOIR925.Domain.Entities;

namespace NOIR925.Application.Services.IServices
{
    public interface IJwtService
    {
        string GenerateToken(User user);
        int? ValidateToken(string token);
    }
}
