using NOIR925.Application.DTOs;

namespace NOIR925.Application.Services.IServices
{
    public interface ICategoryService
    {
        Task<ApiResponse<CategoryDto>> GetByIdAsync(int id);
        Task<ApiResponse<CategoryDto>> GetBySlugAsync(string slug);
        Task<ApiResponse<List<CategoryDto>>> GetAllAsync();
        Task<ApiResponse<List<CategoryDto>>> GetActiveAsync();
        Task<ApiResponse<CategoryDto>> CreateAsync(CreateCategoryDto dto);
        Task<ApiResponse<CategoryDto>> UpdateAsync(int id, CreateCategoryDto dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);
    }
}
