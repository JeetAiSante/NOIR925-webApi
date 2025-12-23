using NOIR925.Domain.Entities;

namespace NOIR925.Application.Interfaces
{
    public interface ICollectionRepository
    {
        Task<Collection?> GetByIdAsync(int id);
        Task<Collection?> GetBySlugAsync(string slug);
        Task<List<Collection>> GetAllAsync();
        Task<List<Collection>> GetFeaturedAsync();
        Task<Collection> AddAsync(Collection collection);
        Task<Collection> UpdateAsync(Collection collection);
        Task<bool> DeleteAsync(int id);
    }
}
