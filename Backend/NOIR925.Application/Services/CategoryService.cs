using NOIR925.Application.DTOs;
using NOIR925.Application.Interfaces;
using NOIR925.Application.Services.IServices;
using NOIR925.Domain.Entities;
using NOIR925.Infrastructure.Repositories;

namespace NOIR925.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<ApiResponse<CategoryDto>> GetByIdAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return ApiResponse<CategoryDto>.ErrorResponse("Category not found");

            return ApiResponse<CategoryDto>.SuccessResponse(MapToDto(category));
        }

        public async Task<ApiResponse<CategoryDto>> GetBySlugAsync(string slug)
        {
            var category = await _categoryRepository.GetBySlugAsync(slug);
            if (category == null)
                return ApiResponse<CategoryDto>.ErrorResponse("Category not found");

            return ApiResponse<CategoryDto>.SuccessResponse(MapToDto(category));
        }

        public async Task<ApiResponse<List<CategoryDto>>> GetAllAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();
            var dtos = categories.Select(MapToDto).ToList();
            return ApiResponse<List<CategoryDto>>.SuccessResponse(dtos);
        }

        public async Task<ApiResponse<List<CategoryDto>>> GetActiveAsync()
        {
            var categories = await _categoryRepository.GetActiveAsync();
            var dtos = categories.Select(MapToDto).ToList();
            return ApiResponse<List<CategoryDto>>.SuccessResponse(dtos);
        }

        public async Task<ApiResponse<CategoryDto>> CreateAsync(CreateCategoryDto dto)
        {
            var category = new Category
            {
                Name = dto.Name,
                Slug = dto.Slug,
                Description = dto.Description,
                ParentCategoryId = dto.ParentCategoryId,
                DisplayOrder = dto.DisplayOrder,
                IsActive = dto.IsActive
            };

            var created = await _categoryRepository.AddAsync(category);
            return ApiResponse<CategoryDto>.SuccessResponse(MapToDto(created), "Category created successfully");
        }

        public async Task<ApiResponse<CategoryDto>> UpdateAsync(int id, CreateCategoryDto dto)
        {
            var existing = await _categoryRepository.GetByIdAsync(id);
            if (existing == null)
                return ApiResponse<CategoryDto>.ErrorResponse("Category not found");

            existing.Name = dto.Name;
            existing.Slug = dto.Slug;
            existing.Description = dto.Description;
            existing.ParentCategoryId = dto.ParentCategoryId;
            existing.DisplayOrder = dto.DisplayOrder;
            existing.IsActive = dto.IsActive;

            var updated = await _categoryRepository.UpdateAsync(existing);
            return ApiResponse<CategoryDto>.SuccessResponse(MapToDto(updated), "Category updated successfully");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var deleted = await _categoryRepository.DeleteAsync(id);
            if (!deleted)
                return ApiResponse<bool>.ErrorResponse("Category not found");

            return ApiResponse<bool>.SuccessResponse(true, "Category deleted successfully");
        }

        private static CategoryDto MapToDto(Category category)
        {
            return new CategoryDto
            {
                CategoryId = category.CategoryId,
                Name = category.Name,
                Slug = category.Slug,
                Description = category.Description,
                ParentCategoryId = category.ParentCategoryId,
                DisplayOrder = category.DisplayOrder,
                IsActive = category.IsActive,
                SubCategories = category.SubCategories?.Select(MapToDto).ToList(),
                ProductCount = category.Products?.Count ?? 0
            };
        }
    }
}
