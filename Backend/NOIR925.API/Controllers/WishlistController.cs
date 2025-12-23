using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NOIR925.Application.DTOs;
using NOIR925.Application.Services.IServices;
using System.Security.Claims;

namespace NOIR925.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistService _wishlistService;

        public WishlistController(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        [HttpGet]
        public async Task<IActionResult> GetMyWishlist()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                return Unauthorized();

            var result = await _wishlistService.GetByUserIdAsync(userId);
            return Ok(result);
        }

        [HttpPost("{productId}")]
        public async Task<IActionResult> Add(int productId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                return Unauthorized();

            var result = await _wishlistService.AddAsync(userId, productId);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("{wishlistId}")]
        public async Task<IActionResult> Remove(int wishlistId)
        {
            var result = await _wishlistService.RemoveAsync(wishlistId);
            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }
    }
}
