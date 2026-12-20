using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace AyoraStyleHub.Models;

public class ApplicationUser : IdentityUser
{
    [Required]
    [StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public CustomerProfile? CustomerProfile { get; set; }

    public ICollection<Address> Addresses { get; set; } = [];
}

public class CustomerProfile
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    [StringLength(30)]
    public string? AlternatePhone { get; set; }

    public DateTime? DateOfBirth { get; set; }

    [StringLength(30)]
    public string? Gender { get; set; }

    public string? ProfileImageUrl { get; set; }

    [StringLength(20)]
    public string? PreferredClothingSize { get; set; }

    [StringLength(20)]
    public string? PreferredShoeSize { get; set; }

    [StringLength(100)]
    public string? StylePreference { get; set; }

    [StringLength(200)]
    public string? FavoriteColors { get; set; }

    public bool WantsSaleAlerts { get; set; } = true;

    public bool WantsNewArrivalAlerts { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class Address
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    [Required]
    [StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string Phone { get; set; } = string.Empty;

    [Required]
    [StringLength(250)]
    public string AddressLine1 { get; set; } = string.Empty;

    [StringLength(250)]
    public string? AddressLine2 { get; set; }

    [StringLength(100)]
    public string? Area { get; set; }

    [StringLength(150)]
    public string? Landmark { get; set; }

    [Required]
    [StringLength(100)]
    public string City { get; set; } = "Burewala";

    [Required]
    [StringLength(100)]
    public string Province { get; set; } = "Punjab";

    [StringLength(20)]
    public string? PostalCode { get; set; }

    [StringLength(100)]
    public string Country { get; set; } = "Pakistan";

    [StringLength(500)]
    public string? DeliveryInstructions { get; set; }

    public bool IsDefault { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Cart
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<CartItem> Items { get; set; } = [];

    [NotMapped]
    public decimal Subtotal =>
        Items.Sum(item => item.LineTotal);

    [NotMapped]
    public int TotalQuantity =>
        Items.Sum(item => item.Quantity);
}

public class CartItem
{
    public int Id { get; set; }

    public int CartId { get; set; }

    public Cart Cart { get; set; } = null!;

    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    public int? ProductVariantId { get; set; }

    public ProductVariant? ProductVariant { get; set; }

    public int Quantity { get; set; } = 1;

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    [StringLength(500)]
    public string? CustomerNote { get; set; }

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    [NotMapped]
    public decimal LineTotal => Quantity * UnitPrice;
}

public class WishlistItem
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    [Range(1, 5)]
    public int Priority { get; set; } = 3;

    public bool NotifyWhenOnSale { get; set; } = true;

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}

public enum FitFeedback
{
    RunsSmall,
    TrueToSize,
    RunsLarge
}

public class Review
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    [Range(1, 5)]
    public int Rating { get; set; }

    [Range(1, 5)]
    public int QualityRating { get; set; }

    public FitFeedback FitFeedback { get; set; } =
        FitFeedback.TrueToSize;

    [StringLength(30)]
    public string? SizePurchased { get; set; }

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(1500)]
    public string Comment { get; set; } = string.Empty;

    public bool WouldRecommend { get; set; } = true;

    public bool IsApproved { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}