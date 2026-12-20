using System.Security.Claims;
using AyoraStyleHub.Data;
using AyoraStyleHub.Models;
using AyoraStyleHub.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AyoraStyleHub.Controllers;

[Authorize]
public class CartController(
    ApplicationDbContext context) : Controller
{
    private string UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var cart = await GetOrCreateCartAsync();

        return View(new CartViewModel
        {
            Items = cart.Items
                .OrderByDescending(item => item.AddedAt)
                .ToList()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(
        int productId,
        int? productVariantId,
        int quantity = 1,
        string? customerNote = null)
    {
        var product = await context.Products
            .Include(item => item.Variants)
            .FirstOrDefaultAsync(item =>
                item.Id == productId &&
                item.IsActive);

        if (product is null)
        {
            TempData["Error"] = "Product was not found.";
            return RedirectToAction("Index", "Shop");
        }

        var variant = product.Variants
            .Where(item => item.IsActive)
            .OrderBy(item => item.Size)
            .ThenBy(item => item.Color)
            .FirstOrDefault(item =>
                !productVariantId.HasValue ||
                item.Id == productVariantId.Value);

        if (variant is null)
        {
            TempData["Error"] =
                "Please select a valid size and color.";
            return RedirectToAction(
                "Details",
                "Shop",
                new { id = productId });
        }

        quantity = Math.Clamp(
            quantity,
            product.MinimumOrderQuantity,
            product.MaximumOrderQuantity);

        if (variant.StockQuantity < quantity)
        {
            TempData["Error"] =
                $"Only {variant.StockQuantity} items are available in {variant.DisplayName}.";
            return RedirectToAction(
                "Details",
                "Shop",
                new { id = productId });
        }

        var cart = await GetOrCreateCartAsync();

        var existingItem = cart.Items.FirstOrDefault(item =>
            item.ProductId == productId &&
            item.ProductVariantId == variant.Id);

        var unitPrice =
            product.SellingPrice + variant.PriceAdjustment;

        if (existingItem is null)
        {
            cart.Items.Add(new CartItem
            {
                ProductId = productId,
                ProductVariantId = variant.Id,
                Quantity = quantity,
                UnitPrice = unitPrice,
                CustomerNote = customerNote,
                AddedAt = DateTime.UtcNow
            });
        }
        else
        {
            var newQuantity =
                existingItem.Quantity + quantity;

            if (newQuantity > variant.StockQuantity)
            {
                TempData["Error"] =
                    $"Only {variant.StockQuantity} items are available in {variant.DisplayName}.";
                return RedirectToAction(nameof(Index));
            }

            existingItem.Quantity = Math.Min(
                newQuantity,
                product.MaximumOrderQuantity);
            existingItem.UnitPrice = unitPrice;
            existingItem.CustomerNote = customerNote;
        }

        cart.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();

        TempData["Success"] =
            $"{product.Name} ({variant.DisplayName}) added to your shopping bag.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateQuantity(
        int cartItemId,
        int quantity)
    {
        var cart = await GetOrCreateCartAsync();

        var item = cart.Items.FirstOrDefault(
            cartItem => cartItem.Id == cartItemId);

        if (item is null)
        {
            TempData["Error"] = "Bag item was not found.";
            return RedirectToAction(nameof(Index));
        }

        var availableStock =
            item.ProductVariant?.StockQuantity ??
            item.Product.StockQuantity;

        quantity = Math.Clamp(
            quantity,
            item.Product.MinimumOrderQuantity,
            item.Product.MaximumOrderQuantity);

        if (quantity > availableStock)
        {
            TempData["Error"] =
                $"Only {availableStock} items are available.";
            return RedirectToAction(nameof(Index));
        }

        item.Quantity = quantity;
        item.UnitPrice =
            item.Product.SellingPrice +
            (item.ProductVariant?.PriceAdjustment ?? 0);
        cart.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        TempData["Success"] = "Shopping bag updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int cartItemId)
    {
        var cart = await GetOrCreateCartAsync();

        var item = cart.Items.FirstOrDefault(
            cartItem => cartItem.Id == cartItemId);

        if (item is not null)
        {
            context.CartItems.Remove(item);
            cart.UpdatedAt = DateTime.UtcNow;
            await context.SaveChangesAsync();
            TempData["Success"] = "Item removed from your bag.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Clear()
    {
        var cart = await GetOrCreateCartAsync();

        context.CartItems.RemoveRange(cart.Items);
        cart.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();

        TempData["Success"] = "Shopping bag cleared.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<Cart> GetOrCreateCartAsync()
    {
        var cart = await context.Carts
            .Include(item => item.Items)
                .ThenInclude(item => item.Product)
                    .ThenInclude(product => product.Category)
            .Include(item => item.Items)
                .ThenInclude(item => item.ProductVariant)
            .FirstOrDefaultAsync(item => item.UserId == UserId);

        if (cart is not null)
        {
            return cart;
        }

        cart = new Cart
        {
            UserId = UserId
        };

        context.Carts.Add(cart);
        await context.SaveChangesAsync();
        return cart;
    }
}