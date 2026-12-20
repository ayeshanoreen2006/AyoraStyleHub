using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AyoraStyleHub.Models;

public enum OrderStatus
{
    Pending,
    Confirmed,
    Packing,
    Packed,
    OutForDelivery,
    Delivered,
    Cancelled
}

public enum PaymentStatus
{
    Pending,
    Paid,
    Failed,
    Refunded
}

public enum PaymentMethod
{
    CashOnDelivery
}

public class Order
{
    public int Id { get; set; }

    [Required]
    [StringLength(30)]
    public string OrderNumber { get; set; } = string.Empty;

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    public int? AddressId { get; set; }

    public Address? Address { get; set; }

    [Required]
    [StringLength(120)]
    public string CustomerName { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string CustomerPhone { get; set; } = string.Empty;

    [Required]
    [StringLength(250)]
    public string DeliveryAddressLine1 { get; set; } = string.Empty;

    [StringLength(250)]
    public string? DeliveryAddressLine2 { get; set; }

    [StringLength(100)]
    public string? Area { get; set; }

    [StringLength(150)]
    public string? Landmark { get; set; }

    [Required]
    [StringLength(100)]
    public string City { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Province { get; set; } = string.Empty;

    [StringLength(20)]
    public string? PostalCode { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Subtotal { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal DeliveryFee { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Discount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    public OrderStatus Status { get; set; } =
        OrderStatus.Pending;

    [StringLength(1000)]
    public string? CustomerNotes { get; set; }

    [StringLength(500)]
    public string? DeliveryInstructions { get; set; }

    public DateTime PlacedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? PackedAt { get; set; }

    public DateTime? DeliveredAt { get; set; }

    public DateTime? CancelledAt { get; set; }

    public ICollection<OrderItem> Items { get; set; } = [];

    public Payment? Payment { get; set; }
}

public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public Order Order { get; set; } = null!;

    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    public int? ProductVariantId { get; set; }

    public ProductVariant? ProductVariant { get; set; }

    [Required]
    [StringLength(50)]
    public string ProductSku { get; set; } = string.Empty;

    [Required]
    [StringLength(180)]
    public string ProductName { get; set; } = string.Empty;

    public string? ProductImageUrl { get; set; }

    [StringLength(30)]
    public string? Size { get; set; }

    [StringLength(50)]
    public string? Color { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    [StringLength(500)]
    public string? CustomerNote { get; set; }

    [NotMapped]
    public decimal LineTotal => Quantity * UnitPrice;
}

public class Payment
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public Order Order { get; set; } = null!;

    public PaymentMethod Method { get; set; } =
        PaymentMethod.CashOnDelivery;

    public PaymentStatus Status { get; set; } =
        PaymentStatus.Pending;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [StringLength(100)]
    public string? TransactionReference { get; set; }

    public DateTime? PaidAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class OutfitBundle
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(180)]
    public string Slug { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    public FashionAudience Audience { get; set; } =
        FashionAudience.Unisex;

    public FashionOccasion Occasion { get; set; } =
        FashionOccasion.Everyday;

    public FashionSeason Season { get; set; } =
        FashionSeason.AllSeason;

    public bool IsActive { get; set; } = true;

    public bool IsFeatured { get; set; }

    public ICollection<OutfitBundleItem> Items { get; set; } = [];

    [NotMapped]
    public decimal TotalPrice =>
        Items.Sum(item =>
            item.Quantity * item.Product.SellingPrice);
}

public class OutfitBundleItem
{
    public int Id { get; set; }

    public int OutfitBundleId { get; set; }

    public OutfitBundle OutfitBundle { get; set; } = null!;

    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    public int Quantity { get; set; } = 1;

    [StringLength(300)]
    public string? ItemNote { get; set; }
}

public enum NotificationType
{
    OrderPlaced,
    OrderStatusChanged,
    OrderCancelled,
    SaleAlert,
    NewArrival,
    ReviewApproved,
    LowStock,
    General
}

public class Notification
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    public NotificationType Type { get; set; } =
        NotificationType.General;

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string Message { get; set; } = string.Empty;

    [StringLength(500)]
    public string? LinkUrl { get; set; }

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ReadAt { get; set; }
}