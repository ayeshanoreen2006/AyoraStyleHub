using System.ComponentModel.DataAnnotations;
using AyoraStyleHub.Models;

namespace AyoraStyleHub.ViewModels;

public class CheckoutItemViewModel
{
    public int ProductId { get; set; }

    public int? ProductVariantId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string? ProductImageUrl { get; set; }

    public string? Size { get; set; }

    public string? Color { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public string? CustomerNote { get; set; }

    public decimal LineTotal => UnitPrice * Quantity;
}

public class CheckoutViewModel
{
    public List<CheckoutItemViewModel> Items { get; set; } = [];

    public List<Address> Addresses { get; set; } = [];

    public CheckoutInput Input { get; set; } = new();

    public bool IsBuyNow { get; set; }

    public decimal Subtotal =>
        Items.Sum(item => item.LineTotal);

    public decimal DeliveryFee =>
        Items.Count == 0 || Subtotal >= 5000
            ? 0
            : 350;

    public decimal Total =>
        Subtotal + DeliveryFee;
}

public class CheckoutInput
{
    public int? AddressId { get; set; }

    public bool SaveAddress { get; set; } = true;

    public bool IsBuyNow { get; set; }

    public int? BuyNowProductId { get; set; }

    public int? BuyNowProductVariantId { get; set; }

    public int BuyNowQuantity { get; set; } = 1;

    public string? BuyNowCustomerNote { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [Phone]
    [StringLength(30)]
    public string Phone { get; set; } = string.Empty;

    [Required]
    [StringLength(250)]
    [Display(Name = "Address Line 1")]
    public string AddressLine1 { get; set; } = string.Empty;

    [StringLength(250)]
    [Display(Name = "Address Line 2")]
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
    [Display(Name = "Postal Code")]
    public string? PostalCode { get; set; }

    [StringLength(1000)]
    [Display(Name = "Order Notes")]
    public string? CustomerNotes { get; set; }

    [StringLength(1000)]
    [Display(Name = "Delivery Instructions")]
    public string? DeliveryInstructions { get; set; }
}