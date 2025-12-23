using NOIR925.Application.DTOs;

namespace NOIR925.Application.Services.IServices
{
    public interface IReviewService
    {
        Task<ApiResponse<List<ReviewDto>>> GetByProductIdAsync(int productId);
        Task<ApiResponse<ReviewDto>> CreateAsync(int userId, CreateReviewDto dto);
        Task<ApiResponse<bool>> DeleteAsync(int reviewId, int userId);
    }
}
