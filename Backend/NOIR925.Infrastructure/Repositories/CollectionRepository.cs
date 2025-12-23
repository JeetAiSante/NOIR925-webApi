using Microsoft.EntityFrameworkCore;
using NOIR925.Application.Interfaces;
using NOIR925.Domain.Entities;
using NOIR925.Infrastructure.Data;

namespace NOIR925.Infrastructure.Repositories
{
    public class CollectionRepository : ICollectionRepository
    {
        private readonly AppDbContext _context;

        public CollectionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Collection?> GetByIdAsync(int id)
        {
            return await _context.Collections
                .Include(c => c.Theme)
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.CollectionId == id);
        }

        public async Task<Collection?> GetBySlugAsync(string slug)
        {
            return await _context.Collections
                .Include(c => c.Theme)
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Slug == slug);
        }

        public async Task<List<Collection>> GetAllAsync()
        {
            return await _context.Collections
                .Include(c => c.Theme)
                .Where(c => c.IsActive)
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();
        }

        public async Task<List<Collection>> GetFeaturedAsync()
        {
            return await _context.Collections
                .Include(c => c.Theme)
                .Where(c => c.IsActive && c.IsFeatured)
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();
        }

        public async Task<Collection> AddAsync(Collection collection)
        {
            collection.CreatedAt = DateTime.UtcNow;
            collection.UpdatedAt = DateTime.UtcNow;
            await _context.Collections.AddAsync(collection);
            await _context.SaveChangesAsync();
            return collection;
        }

        public async Task<Collection> UpdateAsync(Collection collection)
        {
            collection.UpdatedAt = DateTime.UtcNow;
            _context.Collections.Update(collection);
            await _context.SaveChangesAsync();
            return collection;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var collection = await _context.Collections.FindAsync(id);
            if (collection == null) return false;

            _context.Collections.Remove(collection);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
