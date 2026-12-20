using AyoraStyleHub.Models;

namespace AyoraStyleHub.ViewModels;

public class CartViewModel
{
    public List<CartItem> Items { get; set; } = [];

    public decimal Subtotal =>
        Items.Sum(item => item.LineTotal);

    public decimal DeliveryFee =>
        Items.Count == 0 || Subtotal >= 5000
            ? 0
            : 350;

    public decimal Total =>
        Subtotal + DeliveryFee;

    public decimal FreeDeliveryTarget => 5000;

    public decimal AmountForFreeDelivery =>
        Math.Max(0, FreeDeliveryTarget - Subtotal);

    public int FreeDeliveryProgress =>
        Subtotal >= FreeDeliveryTarget
            ? 100
            : (int)Math.Round(
                Subtotal / FreeDeliveryTarget * 100);
}

public class WishlistViewModel
{
    public List<WishlistItem> Items { get; set; } = [];
}