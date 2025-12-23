using NOIR925.Application.DTOs;

namespace NOIR925.Application.Services.IServices
{
    public interface IWishlistService
    {
        Task<ApiResponse<List<WishlistDto>>> GetByUserIdAsync(int userId);
        Task<ApiResponse<WishlistDto>> AddAsync(int userId, int productId);
        Task<ApiResponse<bool>> RemoveAsync(int wishlistId);
    }
}
