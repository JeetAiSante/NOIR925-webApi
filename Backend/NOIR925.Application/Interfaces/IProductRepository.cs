using NOIR925.Application.DTOs;
using NOIR925.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NOIR925.Infrastructure.Repositories
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(int id);
        Task<Product?> GetBySlugAsync(string slug);
        Task<List<Product>> GetAllAsync();
        Task<PaginatedResult<Product>> GetPaginatedAsync(int pageNumber, int pageSize, int? categoryId = null, int? collectionId = null, bool? isTrending = null, bool? isBestSeller = null);
        Task<Product> AddAsync(Product product);
        Task<Product> UpdateAsync(Product product);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
