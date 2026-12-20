using System.ComponentModel.DataAnnotations;
using AyoraStyleHub.Models;

namespace AyoraStyleHub.ViewModels;

public class AdminDashboardViewModel
{
    public int TotalCustomers { get; set; }

    public int TotalProducts { get; set; }

    public int TotalCategories { get; set; }

    public int TotalVariants { get; set; }

    public int TotalOrders { get; set; }

    public int PendingOrders { get; set; }

    public decimal TotalSales { get; set; }

    public List<Order> RecentOrders { get; set; } = [];

    public List<Product> LowStockProducts { get; set; } = [];

    public List<ProductVariant> LowStockVariants { get; set; } = [];

    public List<TopProductViewModel> TopProducts { get; set; } = [];

    public Dictionary<OrderStatus, int> OrderStatusCounts { get; set; } = [];
}

public class TopProductViewModel
{
    public string ProductName { get; set; } = string.Empty;

    public int QuantitySold { get; set; }

    public decimal Sales { get; set; }
}

public class AdminProductsViewModel
{
    public List<Product> Products { get; set; } = [];

    public string? Search { get; set; }
}

public class ProductFormViewModel
{
    public int? Id { get; set; }

    [Required]
    [StringLength(80)]
    public string Sku { get; set; } = string.Empty;

    [Required]
    [StringLength(180)]
    public string Name { get; set; } = string.Empty;

    [StringLength(180)]
    public string? Slug { get; set; }

    [StringLength(100)]
    public string? Brand { get; set; }

    [StringLength(300)]
    [Display(Name = "Short Description")]
    public string? ShortDescription { get; set; }

    [StringLength(3000)]
    public string? Description { get; set; }

    [Range(1, 10000000)]
    public decimal Price { get; set; }

    [Range(0, 10000000)]
    [Display(Name = "Discount Price")]
    public decimal? DiscountPrice { get; set; }

    [Range(0, 100000)]
    [Display(Name = "Stock Quantity")]
    public int StockQuantity { get; set; }

    [StringLength(1000)]
    [Display(Name = "Image URL")]
    public string? ImageUrl { get; set; }

    [Display(Name = "Upload Product Image")]
    public IFormFile? ImageFile { get; set; }

    [Required]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    public FashionAudience Audience { get; set; }

    public FashionSeason Season { get; set; }

    public FashionOccasion Occasion { get; set; }

    [Display(Name = "Product Type")]
    public FashionProductType ProductType { get; set; }

    [Display(Name = "Fit Type")]
    public FitType FitType { get; set; }

    [StringLength(150)]
    [Display(Name = "Fabric / Material")]
    public string? FabricOrMaterial { get; set; }

    [StringLength(1000)]
    [Display(Name = "Care Instructions")]
    public string? CareInstructions { get; set; }

    [StringLength(1000)]
    [Display(Name = "Size Guide")]
    public string? SizeGuide { get; set; }

    [Display(Name = "New Arrival")]
    public bool IsNewArrival { get; set; }

    [Display(Name = "Sale Product")]
    public bool IsSale { get; set; }

    [Display(Name = "Sale Ends At")]
    public DateTime? SaleEndsAt { get; set; }

    [Range(1, 100)]
    [Display(Name = "Minimum Order Quantity")]
    public int MinimumOrderQuantity { get; set; } = 1;

    [Range(1, 100)]
    [Display(Name = "Maximum Order Quantity")]
    public int MaximumOrderQuantity { get; set; } = 5;

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Featured")]
    public bool IsFeatured { get; set; }

    public List<Category> Categories { get; set; } = [];
}

public class AdminCategoriesViewModel
{
    public List<Category> Categories { get; set; } = [];

    public string? Search { get; set; }
}

public class CategoryFormViewModel
{
    public int? Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [StringLength(120)]
    public string? Slug { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    [StringLength(1000)]
    [Display(Name = "Image URL")]
    public string? ImageUrl { get; set; }

    [Display(Name = "Upload Category Image")]
    public IFormFile? ImageFile { get; set; }

    [StringLength(80)]
    [Display(Name = "Bootstrap Icon Class")]
    public string? IconClass { get; set; }

    [StringLength(30)]
    [Display(Name = "Theme Color")]
    public string? ThemeColor { get; set; }

    public FashionAudience Audience { get; set; }

    [Range(0, 1000)]
    [Display(Name = "Display Order")]
    public int DisplayOrder { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}

public class AdminVariantsViewModel
{
    public Product Product { get; set; } = null!;

    public List<ProductVariant> Variants { get; set; } = [];
}

public class VariantFormViewModel
{
    public int? Id { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Sku { get; set; } = string.Empty;

    [StringLength(50)]
    public string? Size { get; set; }

    [StringLength(80)]
    public string? Color { get; set; }

    [StringLength(30)]
    [Display(Name = "Color Hex")]
    public string? ColorHex { get; set; }

    [Range(0, 100000)]
    [Display(Name = "Stock Quantity")]
    public int StockQuantity { get; set; }

    [Display(Name = "Price Adjustment")]
    public decimal PriceAdjustment { get; set; }

    [StringLength(1000)]
    [Display(Name = "Image URL")]
    public string? ImageUrl { get; set; }

    [Display(Name = "Upload Variant Image")]
    public IFormFile? ImageFile { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}

public class AdminOrdersViewModel
{
    public List<Order> Orders { get; set; } = [];

    public string? Search { get; set; }

    public OrderStatus? Status { get; set; }
}

public class AdminCustomerViewModel
{
    public ApplicationUser User { get; set; } = null!;

    public CustomerProfile? Profile { get; set; }

    public int OrderCount { get; set; }

    public decimal TotalSpent { get; set; }

    public DateTime? LastOrderAt { get; set; }

    public bool IsLocked { get; set; }
}

public class AdminCustomersViewModel
{
    public List<AdminCustomerViewModel> Customers { get; set; } = [];

    public string? Search { get; set; }
}

public class AdminReviewsViewModel
{
    public List<Review> Reviews { get; set; } = [];

    public string? Search { get; set; }

    public bool? Approved { get; set; }
}

public class AdminReportsViewModel
{
    public int TotalOrders { get; set; }

    public decimal TotalSales { get; set; }

    public decimal AverageOrderValue { get; set; }

    public List<TopProductViewModel> ProductSales { get; set; } = [];

    public Dictionary<string, decimal> CategorySales { get; set; } = [];

    public Dictionary<string, decimal> AudienceSales { get; set; } = [];

    public Dictionary<OrderStatus, int> OrderStatusCounts { get; set; } = [];
}