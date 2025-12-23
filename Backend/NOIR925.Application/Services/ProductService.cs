using NOIR925.Application.DTOs;
using NOIR925.Application.Services.IServices;
using NOIR925.Domain.Entities;
using NOIR925.Infrastructure.Repositories;

namespace NOIR925.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ApiResponse<ProductDto>> GetByIdAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return ApiResponse<ProductDto>.ErrorResponse("Product not found");

            return ApiResponse<ProductDto>.SuccessResponse(MapToDto(product));
        }

        public async Task<ApiResponse<ProductDto>> GetBySlugAsync(string slug)
        {
            var product = await _productRepository.GetBySlugAsync(slug);
            if (product == null)
                return ApiResponse<ProductDto>.ErrorResponse("Product not found");

            return ApiResponse<ProductDto>.SuccessResponse(MapToDto(product));
        }

        public async Task<ApiResponse<List<ProductDto>>> GetAllAsync()
        {
            var products = await _productRepository.GetAllAsync();
            var dtos = products.Select(MapToDto).ToList();
            return ApiResponse<List<ProductDto>>.SuccessResponse(dtos);
        }

        public async Task<ApiResponse<PaginatedResult<ProductDto>>> GetPaginatedAsync(int pageNumber, int pageSize, int? categoryId = null, int? collectionId = null, bool? isTrending = null, bool? isBestSeller = null)
        {
            var result = await _productRepository.GetPaginatedAsync(pageNumber, pageSize, categoryId, collectionId, isTrending, isBestSeller);

            var paginatedDto = new PaginatedResult<ProductDto>
            {
                Items = result.Items.Select(MapToDto).ToList(),
                TotalCount = result.TotalCount,
                PageNumber = result.PageNumber,
                PageSize = result.PageSize
            };

            return ApiResponse<PaginatedResult<ProductDto>>.SuccessResponse(paginatedDto);
        }

        public async Task<ApiResponse<ProductDto>> CreateAsync(CreateProductDto dto)
        {
            var product = new Product
            {
                CategoryId = dto.CategoryId,
                CollectionId = dto.CollectionId,
                SKU = dto.SKU,
                Name = dto.Name,
                Slug = dto.Slug,
                ShortDescription = dto.ShortDescription,
                LongDescription = dto.LongDescription,
                BasePrice = dto.BasePrice,
                SalePrice = dto.SalePrice,
                Stock = dto.Stock,
                Weight = dto.Weight,
                SilverPurity = dto.SilverPurity,
                Material = dto.Material,
                IsActive = dto.IsActive,
                IsTrending = dto.IsTrending,
                IsBestSeller = dto.IsBestSeller
            };

            var created = await _productRepository.AddAsync(product);
            return ApiResponse<ProductDto>.SuccessResponse(MapToDto(created), "Product created successfully");
        }

        public async Task<ApiResponse<ProductDto>> UpdateAsync(UpdateProductDto dto)
        {
            var existing = await _productRepository.GetByIdAsync(dto.ProductId);
            if (existing == null)
                return ApiResponse<ProductDto>.ErrorResponse("Product not found");

            existing.CategoryId = dto.CategoryId;
            existing.CollectionId = dto.CollectionId;
            existing.SKU = dto.SKU;
            existing.Name = dto.Name;
            existing.Slug = dto.Slug;
            existing.ShortDescription = dto.ShortDescription;
            existing.LongDescription = dto.LongDescription;
            existing.BasePrice = dto.BasePrice;
            existing.SalePrice = dto.SalePrice;
            existing.Stock = dto.Stock;
            existing.Weight = dto.Weight;
            existing.SilverPurity = dto.SilverPurity;
            existing.Material = dto.Material;
            existing.IsActive = dto.IsActive;
            existing.IsTrending = dto.IsTrending;
            existing.IsBestSeller = dto.IsBestSeller;

            var updated = await _productRepository.UpdateAsync(existing);
            return ApiResponse<ProductDto>.SuccessResponse(MapToDto(updated), "Product updated successfully");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var exists = await _productRepository.ExistsAsync(id);
            if (!exists)
                return ApiResponse<bool>.ErrorResponse("Product not found");

            var deleted = await _productRepository.DeleteAsync(id);
            return ApiResponse<bool>.SuccessResponse(deleted, "Product deleted successfully");
        }

        private static ProductDto MapToDto(Product product)
        {
            return new ProductDto
            {
                ProductId = product.ProductId,
                SKU = product.SKU,
                Name = product.Name,
                Slug = product.Slug,
                ShortDescription = product.ShortDescription,
                LongDescription = product.LongDescription,
                BasePrice = product.BasePrice,
                SalePrice = product.SalePrice,
                Stock = product.Stock,
                Weight = product.Weight,
                SilverPurity = product.SilverPurity,
                Material = product.Material,
                IsActive = product.IsActive,
                IsTrending = product.IsTrending,
                IsBestSeller = product.IsBestSeller,
                CategoryName = product.Category?.Name,
                CollectionName = product.Collection?.Name,
                Images = product.Images.Select(i => new ProductImageDto
                {
                    ImageId = i.ImageId,
                    ImageUrl = i.ImageUrl,
                    AltText = i.AltText,
                    IsPrimary = i.IsPrimary,
                    DisplayOrder = i.DisplayOrder
                }).ToList(),
                Variants = product.Variants.Select(v => new ProductVariantDto
                {
                    VariantId = v.VariantId,
                    SKU = v.SKU,
                    Name = v.Name,
                    Size = v.Size,
                    Length = v.Length,
                    AdditionalPrice = v.AdditionalPrice,
                    IsActive = v.IsActive
                }).ToList(),
                AverageRating = product.Reviews.Any() ? product.Reviews.Average(r => r.Rating) : 0,
                ReviewCount = product.Reviews.Count
            };
        }
    }

}
