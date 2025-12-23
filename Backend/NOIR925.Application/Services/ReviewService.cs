using NOIR925.Application.DTOs;
using NOIR925.Application.Interfaces;
using NOIR925.Application.Services.IServices;
using NOIR925.Domain.Entities;
namespace NOIR925.Application.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepository;

        public ReviewService(IReviewRepository reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }

        public async Task<ApiResponse<List<ReviewDto>>> GetByProductIdAsync(int productId)
        {
            var reviews = await _reviewRepository.GetByProductIdAsync(productId);
            var dtos = reviews.Select(MapToDto).ToList();
            return ApiResponse<List<ReviewDto>>.SuccessResponse(dtos);
        }

        public async Task<ApiResponse<ReviewDto>> CreateAsync(int userId, CreateReviewDto dto)
        {
            if (dto.Rating < 1 || dto.Rating > 5)
                return ApiResponse<ReviewDto>.ErrorResponse("Rating must be between 1 and 5");

            var review = new Review
            {
                ProductId = dto.ProductId,
                UserId = userId,
                Rating = dto.Rating,
                Comment = dto.Comment
            };

            var created = await _reviewRepository.AddAsync(review);
            return ApiResponse<ReviewDto>.SuccessResponse(MapToDto(created), "Review added successfully");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int reviewId, int userId)
        {
            var review = await _reviewRepository.GetByIdAsync(reviewId);
            if (review == null)
                return ApiResponse<bool>.ErrorResponse("Review not found");

            if (review.UserId != userId)
                return ApiResponse<bool>.ErrorResponse("Unauthorized to delete this review");

            var deleted = await _reviewRepository.DeleteAsync(reviewId);
            return ApiResponse<bool>.SuccessResponse(deleted, "Review deleted successfully");
        }

        private static ReviewDto MapToDto(Review review)
        {
            return new ReviewDto
            {
                ReviewId = review.ReviewId,
                ProductId = review.ProductId,
                UserId = review.UserId,
                Username = review.User?.Username ?? "Anonymous",
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt
            };
        }
    }
}
