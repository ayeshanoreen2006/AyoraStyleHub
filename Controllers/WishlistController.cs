using System.Security.Claims;
using AyoraStyleHub.Data;
using AyoraStyleHub.Models;
using AyoraStyleHub.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AyoraStyleHub.Controllers;

[Authorize]
public class WishlistController(
    ApplicationDbContext context) : Controller
{
    private string UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var items = await context.WishlistItems
            .AsNoTracking()
            .Include(item => item.Product)
                .ThenInclude(product => product.Category)
            .Include(item => item.Product)
                .ThenInclude(product => product.Variants)
            .Where(item =>
                item.UserId == UserId &&
                item.Product.IsActive)
            .OrderByDescending(item => item.Priority)
            .ThenByDescending(item => item.AddedAt)
            .ToListAsync();

        return View(new WishlistViewModel
        {
            Items = items
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId)
    {
        var product = await context.Products
            .FirstOrDefaultAsync(item =>
                item.Id == productId &&
                item.IsActive);

        if (product is null)
        {
            TempData["Error"] = "Product was not found.";
            return RedirectToAction("Index", "Shop");
        }

        var exists = await context.WishlistItems
            .AnyAsync(item =>
                item.UserId == UserId &&
                item.ProductId == productId);

        if (exists)
        {
            TempData["Error"] =
                "This product is already in your style wishlist.";
            return RedirectToAction(nameof(Index));
        }

        context.WishlistItems.Add(new WishlistItem
        {
            UserId = UserId,
            ProductId = productId,
            Priority = 3,
            NotifyWhenOnSale = true
        });

        await context.SaveChangesAsync();

        TempData["Success"] =
            $"{product.Name} added to your style wishlist.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(
        int wishlistItemId,
        int priority,
        bool notifyWhenOnSale)
    {
        var item = await context.WishlistItems
            .FirstOrDefaultAsync(wishlistItem =>
                wishlistItem.Id == wishlistItemId &&
                wishlistItem.UserId == UserId);

        if (item is null)
        {
            TempData["Error"] = "Wishlist item was not found.";
            return RedirectToAction(nameof(Index));
        }

        item.Priority = Math.Clamp(priority, 1, 5);
        item.NotifyWhenOnSale = notifyWhenOnSale;
        await context.SaveChangesAsync();

        TempData["Success"] = "Style wishlist updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MoveToCart(
        int wishlistItemId)
    {
        var item = await context.WishlistItems
            .Include(wishlistItem => wishlistItem.Product)
                .ThenInclude(product => product.Variants)
            .FirstOrDefaultAsync(wishlistItem =>
                wishlistItem.Id == wishlistItemId &&
                wishlistItem.UserId == UserId);

        if (item is null)
        {
            TempData["Error"] = "Wishlist item was not found.";
            return RedirectToAction(nameof(Index));
        }

        var variant = item.Product.Variants
            .Where(productVariant =>
                productVariant.IsActive &&
                productVariant.StockQuantity > 0)
            .OrderBy(productVariant => productVariant.Size)
            .ThenBy(productVariant => productVariant.Color)
            .FirstOrDefault();

        if (variant is null)
        {
            TempData["Error"] =
                "This product is currently out of stock.";
            return RedirectToAction(nameof(Index));
        }

        var cart = await context.Carts
            .Include(cartItem => cartItem.Items)
            .FirstOrDefaultAsync(cartItem =>
                cartItem.UserId == UserId);

        if (cart is null)
        {
            cart = new Cart { UserId = UserId };
            context.Carts.Add(cart);
        }

        var existingItem = cart.Items.FirstOrDefault(cartItem =>
            cartItem.ProductId == item.ProductId &&
            cartItem.ProductVariantId == variant.Id);

        if (existingItem is null)
        {
            cart.Items.Add(new CartItem
            {
                ProductId = item.ProductId,
                ProductVariantId = variant.Id,
                Quantity = 1,
                UnitPrice =
                    item.Product.SellingPrice +
                    variant.PriceAdjustment
            });
        }
        else if (existingItem.Quantity < variant.StockQuantity)
        {
            existingItem.Quantity++;
        }

        context.WishlistItems.Remove(item);
        cart.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();

        TempData["Success"] =
            "Product moved to your shopping bag.";

        return RedirectToAction("Index", "Cart");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(
        int wishlistItemId)
    {
        var item = await context.WishlistItems
            .FirstOrDefaultAsync(wishlistItem =>
                wishlistItem.Id == wishlistItemId &&
                wishlistItem.UserId == UserId);

        if (item is not null)
        {
            context.WishlistItems.Remove(item);
            await context.SaveChangesAsync();
            TempData["Success"] =
                "Product removed from your style wishlist.";
        }

        return RedirectToAction(nameof(Index));
    }
}