using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NOIR925.Application.DTOs;
using NOIR925.Application.Services.IServices;
using System.Security.Claims;

namespace NOIR925.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpGet("product/{productId}")]
        public async Task<IActionResult> GetByProductId(int productId)
        {
            var result = await _reviewService.GetByProductIdAsync(productId);
            return Ok(result);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] CreateReviewDto dto)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                return Unauthorized();

            var result = await _reviewService.CreateAsync(userId, dto);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("{reviewId}")]
        [Authorize]
        public async Task<IActionResult> Delete(int reviewId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                return Unauthorized();

            var result = await _reviewService.DeleteAsync(reviewId, userId);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
