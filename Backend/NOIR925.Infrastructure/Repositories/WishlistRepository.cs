using Microsoft.EntityFrameworkCore;
using NOIR925.Application.DTOs;
using NOIR925.Application.Interfaces;
using NOIR925.Domain.Entities;
using NOIR925.Infrastructure.Data;

namespace NOIR925.Infrastructure.Repositories
{
    public class WishlistRepository : IWishlistRepository
    {
        private readonly AppDbContext _context;

        public WishlistRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Wishlist>> GetByUserIdAsync(int userId)
        {
            return await _context.Wishlist
                .Include(w => w.Product)
                    .ThenInclude(p => p.Images)
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.AddedAt)
                .ToListAsync();
        }

        public async Task<Wishlist?> GetByUserAndProductAsync(int userId, int productId)
        {
            return await _context.Wishlist
                .FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId);
        }

        public async Task<Wishlist> AddAsync(Wishlist wishlist)
        {
            wishlist.AddedAt = DateTime.UtcNow;
            await _context.Wishlist.AddAsync(wishlist);
            await _context.SaveChangesAsync();
            return wishlist;
        }

        public async Task<bool> RemoveAsync(int wishlistId)
        {
            var wishlist = await _context.Wishlist.FindAsync(wishlistId);
            if (wishlist == null) return false;

            _context.Wishlist.Remove(wishlist);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int userId, int productId)
        {
            return await _context.Wishlist
                .AnyAsync(w => w.UserId == userId && w.ProductId == productId);
        }
    }
}
