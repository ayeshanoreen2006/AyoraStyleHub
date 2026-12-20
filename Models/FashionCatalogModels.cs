using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AyoraStyleHub.Models;

public enum FashionAudience
{
    Women,
    Men,
    Unisex
}

public enum FashionSeason
{
    Spring,
    Summer,
    Autumn,
    Winter,
    AllSeason
}

public enum FashionOccasion
{
    Everyday,
    Casual,
    Formal,
    Office,
    Party,
    Wedding,
    Festive,
    Sports
}

public enum FashionProductType
{
    Clothing,
    Shoes,
    Bag,
    Watch,
    Sunglasses,
    Jewelry,
    Accessory,
    Fragrance
}

public enum FitType
{
    Regular,
    Slim,
    Relaxed,
    Oversized,
    Skinny,
    Straight,
    NotApplicable
}

public class Category
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string Slug { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    [StringLength(100)]
    public string IconClass { get; set; } = "bi-bag";

    [StringLength(20)]
    public string ThemeColor { get; set; } = "#7f1d1d";

    public FashionAudience Audience { get; set; } =
        FashionAudience.Unisex;

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Product> Products { get; set; } = [];
}

public class Product
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Sku { get; set; } = string.Empty;

    [Required]
    [StringLength(180)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Slug { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Brand { get; set; }

    [StringLength(300)]
    public string? ShortDescription { get; set; }

    [StringLength(3000)]
    public string? Description { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? DiscountPrice { get; set; }

    public int StockQuantity { get; set; }

    public string? ImageUrl { get; set; }

    public FashionAudience Audience { get; set; } =
        FashionAudience.Unisex;

    public FashionSeason Season { get; set; } =
        FashionSeason.AllSeason;

    public FashionOccasion Occasion { get; set; } =
        FashionOccasion.Everyday;

    public FashionProductType ProductType { get; set; } =
        FashionProductType.Clothing;

    public FitType FitType { get; set; } = FitType.Regular;

    [StringLength(150)]
    public string? FabricOrMaterial { get; set; }

    [StringLength(1000)]
    public string? CareInstructions { get; set; }

    [StringLength(1000)]
    public string? SizeGuide { get; set; }

    public bool IsNewArrival { get; set; }

    public bool IsSale { get; set; }

    public DateTime? SaleEndsAt { get; set; }

    public int MinimumOrderQuantity { get; set; } = 1;

    public int MaximumOrderQuantity { get; set; } = 5;

    public bool IsActive { get; set; } = true;

    public bool IsFeatured { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public int CategoryId { get; set; }

    public Category Category { get; set; } = null!;

    public ICollection<ProductVariant> Variants { get; set; } = [];

    [NotMapped]
    public decimal SellingPrice =>
        DiscountPrice.HasValue &&
        DiscountPrice.Value > 0 &&
        DiscountPrice.Value < Price
            ? DiscountPrice.Value
            : Price;

    [NotMapped]
    public bool IsInStock =>
        StockQuantity > 0 ||
        Variants.Any(variant =>
            variant.IsActive &&
            variant.StockQuantity > 0);

    [NotMapped]
    public int TotalStock =>
        Variants.Count == 0
            ? StockQuantity
            : Variants
                .Where(variant => variant.IsActive)
                .Sum(variant => variant.StockQuantity);

    [NotMapped]
    public string AudienceLabel => Audience.ToString();

    [NotMapped]
    public string SeasonLabel => Season switch
    {
        FashionSeason.AllSeason => "All Season",
        _ => Season.ToString()
    };
}

public class ProductVariant
{
    public int Id { get; set; }

    [Required]
    [StringLength(60)]
    public string Sku { get; set; } = string.Empty;

    [StringLength(30)]
    public string? Size { get; set; }

    [StringLength(50)]
    public string? Color { get; set; }

    [StringLength(20)]
    public string? ColorHex { get; set; }

    public int StockQuantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal PriceAdjustment { get; set; }

    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; } = true;

    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    [NotMapped]
    public string DisplayName
    {
        get
        {
            var parts = new List<string>();

            if (!string.IsNullOrWhiteSpace(Size))
            {
                parts.Add($"Size {Size}");
            }

            if (!string.IsNullOrWhiteSpace(Color))
            {
                parts.Add(Color);
            }

            return parts.Count == 0
                ? "Standard"
                : string.Join(" / ", parts);
        }
    }
}