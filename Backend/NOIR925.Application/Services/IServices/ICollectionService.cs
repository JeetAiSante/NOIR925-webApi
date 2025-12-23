using NOIR925.Application.DTOs;

namespace NOIR925.Application.Services.IServices
{
    public interface ICollectionService
    {
        Task<ApiResponse<CollectionDto>> GetByIdAsync(int id);
        Task<ApiResponse<CollectionDto>> GetBySlugAsync(string slug);
        Task<ApiResponse<List<CollectionDto>>> GetAllAsync();
        Task<ApiResponse<List<CollectionDto>>> GetFeaturedAsync();
    }
}
