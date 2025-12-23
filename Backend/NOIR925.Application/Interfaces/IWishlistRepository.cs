using NOIR925.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NOIR925.Application.Interfaces
{
    public interface IWishlistRepository
    {
        Task<List<Wishlist>> GetByUserIdAsync(int userId);
        Task<Wishlist?> GetByUserAndProductAsync(int userId, int productId);
        Task<Wishlist> AddAsync(Wishlist wishlist);
        Task<bool> RemoveAsync(int wishlistId);
        Task<bool> ExistsAsync(int userId, int productId);
    }
}
