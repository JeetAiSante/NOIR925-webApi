using NOIR925.Application.DTOs;
namespace NOIR925.Application.Services.IServices
{
    public interface IProductService
    {
        Task<ApiResponse<ProductDto>> GetByIdAsync(int id);
        Task<ApiResponse<ProductDto>> GetBySlugAsync(string slug);
        Task<ApiResponse<List<ProductDto>>> GetAllAsync();
        Task<ApiResponse<PaginatedResult<ProductDto>>> GetPaginatedAsync(int pageNumber, int pageSize, int? categoryId = null, int? collectionId = null, bool? isTrending = null, bool? isBestSeller = null);
        Task<ApiResponse<ProductDto>> CreateAsync(CreateProductDto dto);
        Task<ApiResponse<ProductDto>> UpdateAsync(UpdateProductDto dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);
    }
}
