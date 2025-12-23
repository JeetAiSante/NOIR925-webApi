using NOIR925.Application.DTOs;
using NOIR925.Application.Interfaces;
using NOIR925.Application.Services.IServices;
using NOIR925.Domain.Entities;

namespace NOIR925.Application.Services
{
    public class WishlistService : IWishlistService
    {
        private readonly IWishlistRepository _wishlistRepository;

        public WishlistService(IWishlistRepository wishlistRepository)
        {
            _wishlistRepository = wishlistRepository;
        }

        public async Task<ApiResponse<List<WishlistDto>>> GetByUserIdAsync(int userId)
        {
            var wishlists = await _wishlistRepository.GetByUserIdAsync(userId);
            var dtos = wishlists.Select(MapToDto).ToList();
            return ApiResponse<List<WishlistDto>>.SuccessResponse(dtos);
        }

        public async Task<ApiResponse<WishlistDto>> AddAsync(int userId, int productId)
        {
            var exists = await _wishlistRepository.ExistsAsync(userId, productId);
            if (exists)
                return ApiResponse<WishlistDto>.ErrorResponse("Product already in wishlist");

            var wishlist = new Wishlist
            {
                UserId = userId,
                ProductId = productId
            };

            var created = await _wishlistRepository.AddAsync(wishlist);
            return ApiResponse<WishlistDto>.SuccessResponse(MapToDto(created), "Added to wishlist");
        }

        public async Task<ApiResponse<bool>> RemoveAsync(int wishlistId)
        {
            var removed = await _wishlistRepository.RemoveAsync(wishlistId);
            if (!removed)
                return ApiResponse<bool>.ErrorResponse("Wishlist item not found");

            return ApiResponse<bool>.SuccessResponse(true, "Removed from wishlist");
        }

        private static WishlistDto MapToDto(Wishlist wishlist)
        {
            return new WishlistDto
            {
                WishlistId = wishlist.WishlistId,
                ProductId = wishlist.ProductId,
                ProductName = wishlist.Product?.Name ?? string.Empty,
                ProductSlug = wishlist.Product?.Slug ?? string.Empty,
                BasePrice = wishlist.Product?.BasePrice ?? 0,
                SalePrice = wishlist.Product?.SalePrice,
                PrimaryImage = wishlist.Product?.Images.FirstOrDefault(i => i.IsPrimary)?.ImageUrl,
                AddedAt = wishlist.AddedAt
            };
        }
    }
}
