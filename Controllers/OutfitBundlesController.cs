using System.Security.Claims;
using AyoraStyleHub.Data;
using AyoraStyleHub.Models;
using AyoraStyleHub.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AyoraStyleHub.Controllers;

public class OutfitBundlesController(
    ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index(
        FashionAudience? audience,
        FashionOccasion? occasion,
        FashionSeason? season)
    {
        var query = context.OutfitBundles
            .AsNoTracking()
            .Include(bundle => bundle.Items)
                .ThenInclude(item => item.Product)
            .Where(bundle => bundle.IsActive)
            .AsQueryable();

        if (audience.HasValue)
        {
            query = query.Where(bundle =>
                bundle.Audience == audience.Value ||
                bundle.Audience == FashionAudience.Unisex);
        }

        if (occasion.HasValue)
        {
            query = query.Where(bundle =>
                bundle.Occasion == occasion.Value);
        }

        if (season.HasValue)
        {
            query = query.Where(bundle =>
                bundle.Season == season.Value ||
                bundle.Season == FashionSeason.AllSeason);
        }

        var bundles = await query
            .OrderByDescending(bundle => bundle.IsFeatured)
            .ThenBy(bundle => bundle.Name)
            .ToListAsync();

        return View(new OutfitBundleListViewModel
        {
            Bundles = bundles,
            Audience = audience,
            Occasion = occasion,
            Season = season
        });
    }

    public async Task<IActionResult> Details(int id)
    {
        var bundle = await context.OutfitBundles
            .AsNoTracking()
            .Include(item => item.Items)
                .ThenInclude(item => item.Product)
                    .ThenInclude(product => product.Category)
            .Include(item => item.Items)
                .ThenInclude(item => item.Product)
                    .ThenInclude(product => product.Variants)
            .FirstOrDefaultAsync(item =>
                item.Id == id &&
                item.IsActive);

        if (bundle is null)
        {
            return NotFound();
        }

        return View(new OutfitBundleDetailsViewModel
        {
            Bundle = bundle
        });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToCart(int id)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier)!;

        var bundle = await context.OutfitBundles
            .Include(item => item.Items)
                .ThenInclude(item => item.Product)
                    .ThenInclude(product => product.Variants)
            .FirstOrDefaultAsync(item =>
                item.Id == id &&
                item.IsActive);

        if (bundle is null)
        {
            TempData["Error"] = "Outfit bundle was not found.";
            return RedirectToAction(nameof(Index));
        }

        var selectedItems = new List<
            (OutfitBundleItem BundleItem,
             ProductVariant Variant)>();

        foreach (var bundleItem in bundle.Items)
        {
            var variant = bundleItem.Product.Variants
                .Where(productVariant =>
                    productVariant.IsActive &&
                    productVariant.StockQuantity >=
                    bundleItem.Quantity)
                .OrderBy(productVariant =>
                    productVariant.Size)
                .ThenBy(productVariant =>
                    productVariant.Color)
                .FirstOrDefault();

            if (!bundleItem.Product.IsActive ||
                variant is null)
            {
                TempData["Error"] =
                    $"{bundleItem.Product.Name} is not available in enough stock.";
                return RedirectToAction(
                    nameof(Details),
                    new { id });
            }

            selectedItems.Add((bundleItem, variant));
        }

        var cart = await context.Carts
            .Include(item => item.Items)
            .FirstOrDefaultAsync(item =>
                item.UserId == userId);

        if (cart is null)
        {
            cart = new Cart { UserId = userId };
            context.Carts.Add(cart);
        }

        foreach (var selected in selectedItems)
        {
            var product = selected.BundleItem.Product;
            var variant = selected.Variant;
            var quantity = selected.BundleItem.Quantity;

            var existingItem = cart.Items.FirstOrDefault(item =>
                item.ProductId == product.Id &&
                item.ProductVariantId == variant.Id);

            var unitPrice =
                product.SellingPrice +
                variant.PriceAdjustment;

            if (existingItem is null)
            {
                cart.Items.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductVariantId = variant.Id,
                    Quantity = quantity,
                    UnitPrice = unitPrice,
                    CustomerNote =
                        $"Part of {bundle.Name} outfit bundle",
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
                        $"{product.Name} does not have enough stock for this outfit.";
                    return RedirectToAction(
                        nameof(Details),
                        new { id });
                }

                existingItem.Quantity = Math.Min(
                    newQuantity,
                    product.MaximumOrderQuantity);
                existingItem.UnitPrice = unitPrice;
                existingItem.CustomerNote =
                    $"Part of {bundle.Name} outfit bundle";
            }
        }

        cart.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();

        TempData["Success"] =
            $"{bundle.Name} complete outfit added to your shopping bag.";

        return RedirectToAction("Index", "Cart");
    }
}