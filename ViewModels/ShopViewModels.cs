using AyoraStyleHub.Models;

namespace AyoraStyleHub.ViewModels;

public class ShopViewModel
{
    public List<Product> Products { get; set; } = [];

    public List<Category> Categories { get; set; } = [];

    public string? Search { get; set; }

    public string? Category { get; set; }

    public FashionAudience? Audience { get; set; }

    public FashionSeason? Season { get; set; }

    public FashionOccasion? Occasion { get; set; }

    public FashionProductType? ProductType { get; set; }

    public FitType? FitType { get; set; }

    public string? Size { get; set; }

    public string? Color { get; set; }

    public decimal? MinPrice { get; set; }

    public decimal? MaxPrice { get; set; }

    public bool InStockOnly { get; set; }

    public bool SaleOnly { get; set; }

    public bool NewArrivalsOnly { get; set; }

    public string Sort { get; set; } = "featured";

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 12;

    public int TotalProducts { get; set; }

    public int TotalPages =>
        Math.Max(
            1,
            (int)Math.Ceiling(
                TotalProducts / (double)PageSize));
}

public class ProductDetailsViewModel
{
    public Product Product { get; set; } = null!;

    public List<Product> RelatedProducts { get; set; } = [];

    public List<Review> Reviews { get; set; } = [];

    public bool CanReview { get; set; }

    public bool HasReviewed { get; set; }

    public double AverageRating { get; set; }

    public double AverageQualityRating { get; set; }
}