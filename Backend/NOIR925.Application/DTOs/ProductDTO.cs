namespace NOIR925.Application.DTOs
{
    public class ProductDto
    {
        public int ProductId { get; set; }
        public string SKU { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? ShortDescription { get; set; }
        public string? LongDescription { get; set; }
        public decimal BasePrice { get; set; }
        public decimal? SalePrice { get; set; }
        public int Stock { get; set; }
        public decimal? Weight { get; set; }
        public string SilverPurity { get; set; } = "925";
        public string Material { get; set; } = "Sterling Silver";
        public bool IsActive { get; set; }
        public bool IsTrending { get; set; }
        public bool IsBestSeller { get; set; }
        public string? CategoryName { get; set; }
        public string? CollectionName { get; set; }
        public List<ProductImageDto> Images { get; set; } = new();
        public List<ProductVariantDto> Variants { get; set; } = new();
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
    }

    public class ProductImageDto
    {
        public int ImageId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string? AltText { get; set; }
        public bool IsPrimary { get; set; }
        public int DisplayOrder { get; set; }
    }

    public class ProductVariantDto
    {
        public int VariantId { get; set; }
        public string SKU { get; set; } = string.Empty;
        public string? Name { get; set; }
        public string? Size { get; set; }
        public decimal? Length { get; set; }
        public decimal AdditionalPrice { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateProductDto
    {
        public int CategoryId { get; set; }
        public int? CollectionId { get; set; }
        public string SKU { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? ShortDescription { get; set; }
        public string? LongDescription { get; set; }
        public decimal BasePrice { get; set; }
        public decimal? SalePrice { get; set; }
        public int Stock { get; set; }
        public decimal? Weight { get; set; }
        public string SilverPurity { get; set; } = "925";
        public string Material { get; set; } = "Sterling Silver";
        public bool IsActive { get; set; } = true;
        public bool IsTrending { get; set; }
        public bool IsBestSeller { get; set; }
    }

    public class UpdateProductDto : CreateProductDto
    {
        public int ProductId { get; set; }
    }
}
