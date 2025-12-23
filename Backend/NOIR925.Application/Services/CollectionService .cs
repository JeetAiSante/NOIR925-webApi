using NOIR925.Application.DTOs;
using NOIR925.Application.Interfaces;
using NOIR925.Application.Services.IServices;
using NOIR925.Domain.Entities;
using NOIR925.Infrastructure.Repositories;

namespace NOIR925.Application.Services
{
    public class CollectionService : ICollectionService
    {
        private readonly ICollectionRepository _collectionRepository;

        public CollectionService(ICollectionRepository collectionRepository)
        {
            _collectionRepository = collectionRepository;
        }

        public async Task<ApiResponse<CollectionDto>> GetByIdAsync(int id)
        {
            var collection = await _collectionRepository.GetByIdAsync(id);
            if (collection == null)
                return ApiResponse<CollectionDto>.ErrorResponse("Collection not found");

            return ApiResponse<CollectionDto>.SuccessResponse(MapToDto(collection));
        }

        public async Task<ApiResponse<CollectionDto>> GetBySlugAsync(string slug)
        {
            var collection = await _collectionRepository.GetBySlugAsync(slug);
            if (collection == null)
                return ApiResponse<CollectionDto>.ErrorResponse("Collection not found");

            return ApiResponse<CollectionDto>.SuccessResponse(MapToDto(collection));
        }

        public async Task<ApiResponse<List<CollectionDto>>> GetAllAsync()
        {
            var collections = await _collectionRepository.GetAllAsync();
            var dtos = collections.Select(MapToDto).ToList();
            return ApiResponse<List<CollectionDto>>.SuccessResponse(dtos);
        }

        public async Task<ApiResponse<List<CollectionDto>>> GetFeaturedAsync()
        {
            var collections = await _collectionRepository.GetFeaturedAsync();
            var dtos = collections.Select(MapToDto).ToList();
            return ApiResponse<List<CollectionDto>>.SuccessResponse(dtos);
        }

        private static CollectionDto MapToDto(Collection collection)
        {
            return new CollectionDto
            {
                CollectionId = collection.CollectionId,
                Name = collection.Name,
                Slug = collection.Slug,
                ThemeName = collection.Theme?.Name,
                DisplayOrder = collection.DisplayOrder,
                IsActive = collection.IsActive,
                IsFeatured = collection.IsFeatured,
                StartDate = collection.StartDate,
                EndDate = collection.EndDate,
                ProductCount = collection.Products?.Count ?? 0
            };
        }
    }
}
