using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NOIR925.Application.DTOs;
using NOIR925.Application.Services.IServices;

namespace NOIR925.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 12,
            [FromQuery] int? categoryId = null, [FromQuery] int? collectionId = null,
            [FromQuery] bool? isTrending = null, [FromQuery] bool? isBestSeller = null)
        {
            var result = await _productService.GetPaginatedAsync(pageNumber, pageSize, categoryId, collectionId, isTrending, isBestSeller);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _productService.GetByIdAsync(id);
            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }

        [HttpGet("slug/{slug}")]
        public async Task<IActionResult> GetBySlug(string slug)
        {
            var result = await _productService.GetBySlugAsync(slug);
            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
        {
            var result = await _productService.CreateAsync(dto);
            if (!result.Success)
                return BadRequest(result);

            return CreatedAtAction(nameof(GetById), new { id = result.Data?.ProductId }, result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateProductDto dto)
        {
            var updateDto = new UpdateProductDto
            {
                ProductId = id,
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

            var result = await _productService.UpdateAsync(updateDto);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _productService.DeleteAsync(id);
            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }
    }
}
