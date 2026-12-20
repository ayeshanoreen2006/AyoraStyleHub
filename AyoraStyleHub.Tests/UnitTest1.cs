using AyoraStyleHub.Models;
using AyoraStyleHub.ViewModels;

namespace AyoraStyleHub.Tests;

public class AyoraStyleHubTests
{
    [Fact]
    public void Product_UsesDiscountPrice_WhenDiscountIsValid()
    {
        var product = new Product
        {
            Price = 10000,
            DiscountPrice = 7500
        };

        Assert.Equal(7500, product.SellingPrice);
    }

    [Fact]
    public void Product_UsesRegularPrice_WhenDiscountIsMissing()
    {
        var product = new Product
        {
            Price = 10000,
            DiscountPrice = null
        };

        Assert.Equal(10000, product.SellingPrice);
    }

    [Fact]
    public void Product_IsInStock_WhenVariantStockExists()
    {
        var product = new Product
        {
            StockQuantity = 0,
            Variants =
            [
                new ProductVariant
                {
                    Size = "M",
                    Color = "Black",
                    StockQuantity = 5,
                    IsActive = true
                }
            ]
        };

        Assert.True(product.IsInStock);
        Assert.Equal(5, product.TotalStock);
    }

    [Fact]
    public void Product_IsOutOfStock_WhenAllVariantStockIsZero()
    {
        var product = new Product
        {
            StockQuantity = 0,
            Variants =
            [
                new ProductVariant
                {
                    Size = "M",
                    Color = "Black",
                    StockQuantity = 0,
                    IsActive = true
                }
            ]
        };

        Assert.False(product.IsInStock);
        Assert.Equal(0, product.TotalStock);
    }

    [Fact]
    public void Variant_DisplayName_CombinesSizeAndColor()
    {
        var variant = new ProductVariant
        {
            Size = "L",
            Color = "Maroon"
        };

        Assert.Equal("Size L / Maroon", variant.DisplayName);
    }

    [Fact]
    public void CartItem_LineTotal_MultipliesPriceAndQuantity()
    {
        var item = new CartItem
        {
            UnitPrice = 4500,
            Quantity = 3
        };

        Assert.Equal(13500, item.LineTotal);
    }

    [Fact]
    public void Cart_Subtotal_AddsAllItems()
    {
        var cart = new Cart
        {
            Items =
            [
                new CartItem
                {
                    UnitPrice = 3000,
                    Quantity = 2
                },
                new CartItem
                {
                    UnitPrice = 1500,
                    Quantity = 1
                }
            ]
        };

        Assert.Equal(7500, cart.Subtotal);
        Assert.Equal(3, cart.TotalQuantity);
    }

    [Fact]
    public void Checkout_AddsDeliveryFee_BelowFreeDeliveryTarget()
    {
        var model = new CheckoutViewModel
        {
            Items =
            [
                new CheckoutItemViewModel
                {
                    UnitPrice = 2000,
                    Quantity = 2
                }
            ]
        };

        Assert.Equal(4000, model.Subtotal);
        Assert.Equal(350, model.DeliveryFee);
        Assert.Equal(4350, model.Total);
    }

    [Fact]
    public void Checkout_GivesFreeDelivery_AtFiveThousand()
    {
        var model = new CheckoutViewModel
        {
            Items =
            [
                new CheckoutItemViewModel
                {
                    UnitPrice = 2500,
                    Quantity = 2
                }
            ]
        };

        Assert.Equal(5000, model.Subtotal);
        Assert.Equal(0, model.DeliveryFee);
        Assert.Equal(5000, model.Total);
    }

    [Fact]
    public void CartViewModel_CalculatesFreeDeliveryProgress()
    {
        var model = new CartViewModel
        {
            Items =
            [
                new CartItem
                {
                    UnitPrice = 1250,
                    Quantity = 2
                }
            ]
        };

        Assert.Equal(2500, model.Subtotal);
        Assert.Equal(2500, model.AmountForFreeDelivery);
        Assert.Equal(50, model.FreeDeliveryProgress);
    }

    [Fact]
    public void OrderItem_LineTotal_MultipliesPriceAndQuantity()
    {
        var item = new OrderItem
        {
            UnitPrice = 6200,
            Quantity = 2
        };

        Assert.Equal(12400, item.LineTotal);
    }

    [Fact]
    public void OutfitBundle_TotalPrice_AddsAllProducts()
    {
        var bundle = new OutfitBundle
        {
            Items =
            [
                new OutfitBundleItem
                {
                    Quantity = 1,
                    Product = new Product
                    {
                        Price = 12000,
                        DiscountPrice = 9999
                    }
                },
                new OutfitBundleItem
                {
                    Quantity = 2,
                    Product = new Product
                    {
                        Price = 2500
                    }
                }
            ]
        };

        Assert.Equal(14999, bundle.TotalPrice);
    }

    [Fact]
    public void EmptyCheckout_HasZeroTotal()
    {
        var model = new CheckoutViewModel();

        Assert.Equal(0, model.Subtotal);
        Assert.Equal(0, model.DeliveryFee);
        Assert.Equal(0, model.Total);
    }
}