using NOIR925.Application.DTOs;

namespace NOIR925.Application.Services.IServices
{
    public interface IOrderService
    {
        Task<ApiResponse<OrderDto>> GetByIdAsync(int id);
        Task<ApiResponse<List<OrderDto>>> GetByUserIdAsync(int userId);
        Task<ApiResponse<PaginatedResult<OrderDto>>> GetPaginatedAsync(int pageNumber, int pageSize, int? userId = null, string? status = null);
        Task<ApiResponse<OrderDto>> CreateAsync(CreateOrderDto dto);
        Task<ApiResponse<bool>> UpdateStatusAsync(int orderId, string status);
    }
}
