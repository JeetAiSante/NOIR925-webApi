using NOIR925.Application.DTOs;
using NOIR925.Domain.Entities;

namespace NOIR925.Application.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order?> GetByIdAsync(int id);
        Task<List<Order>> GetByUserIdAsync(int userId);
        Task<PaginatedResult<Order>> GetPaginatedAsync(int pageNumber, int pageSize, int? userId = null, string? status = null);
        Task<Order> AddAsync(Order order);
        Task<Order> UpdateAsync(Order order);
        Task<bool> UpdateStatusAsync(int orderId, string status);
    }
}
