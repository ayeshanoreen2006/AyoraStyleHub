using System.Security.Claims;
using AyoraStyleHub.Data;
using AyoraStyleHub.Models;
using AyoraStyleHub.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AyoraStyleHub.Controllers;

public class ShopController(
    ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index(
        string? search,
        string? category,
        FashionAudience? audience,
        FashionSeason? season,
        FashionOccasion? occasion,
        FashionProductType? productType,
        FitType? fitType,
        string? size,
        string? color,
        decimal? minPrice,
        decimal? maxPrice,
        bool inStockOnly = false,
        bool saleOnly = false,
        bool newArrivalsOnly = false,
        string sort = "featured",
        int page = 1)
    {
        const int pageSize = 12;
        page = Math.Max(1, page);

        var query = context.Products
            .AsNoTracking()
            .Include(product => product.Category)
            .Include(product => product.Variants)
            .Where(product => product.IsActive)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();

            query = query.Where(product =>
                product.Name.ToLower().Contains(term) ||
                product.Sku.ToLower().Contains(term) ||
                (product.Brand != null &&
                 product.Brand.ToLower().Contains(term)) ||
                product.Category.Name.ToLower().Contains(term) ||
                (product.ShortDescription != null &&
                 product.ShortDescription
                     .ToLower()
                     .Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(product =>
                product.Category.Slug == category);
        }

        if (audience.HasValue)
        {
            query = query.Where(product =>
                product.Audience == audience.Value ||
                product.Audience == FashionAudience.Unisex);
        }

        if (season.HasValue)
        {
            query = query.Where(product =>
                product.Season == season.Value ||
                product.Season == FashionSeason.AllSeason);
        }

        if (occasion.HasValue)
        {
            query = query.Where(product =>
                product.Occasion == occasion.Value);
        }

        if (productType.HasValue)
        {
            query = query.Where(product =>
                product.ProductType == productType.Value);
        }

        if (fitType.HasValue)
        {
            query = query.Where(product =>
                product.FitType == fitType.Value);
        }

        if (!string.IsNullOrWhiteSpace(size))
        {
            query = query.Where(product =>
                product.Variants.Any(variant =>
                    variant.IsActive &&
                    variant.Size == size));
        }

        if (!string.IsNullOrWhiteSpace(color))
        {
            query = query.Where(product =>
                product.Variants.Any(variant =>
                    variant.IsActive &&
                    variant.Color == color));
        }

        if (minPrice.HasValue)
        {
            query = query.Where(product =>
                (product.DiscountPrice.HasValue &&
                 product.DiscountPrice.Value > 0 &&
                 product.DiscountPrice.Value < product.Price
                    ? product.DiscountPrice.Value
                    : product.Price) >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(product =>
                (product.DiscountPrice.HasValue &&
                 product.DiscountPrice.Value > 0 &&
                 product.DiscountPrice.Value < product.Price
                    ? product.DiscountPrice.Value
                    : product.Price) <= maxPrice.Value);
        }

        if (inStockOnly)
        {
            query = query.Where(product =>
                product.StockQuantity > 0 ||
                product.Variants.Any(variant =>
                    variant.IsActive &&
                    variant.StockQuantity > 0));
        }

        if (saleOnly)
        {
            query = query.Where(product =>
                product.IsSale &&
                product.DiscountPrice.HasValue);
        }

        if (newArrivalsOnly)
        {
            query = query.Where(product =>
                product.IsNewArrival);
        }

        query = sort switch
        {
            "newest" => query
                .OrderByDescending(product => product.CreatedAt),
            "price-low" => query.OrderBy(product =>
                product.DiscountPrice.HasValue &&
                product.DiscountPrice.Value > 0 &&
                product.DiscountPrice.Value < product.Price
                    ? product.DiscountPrice.Value
                    : product.Price),
            "price-high" => query.OrderByDescending(product =>
                product.DiscountPrice.HasValue &&
                product.DiscountPrice.Value > 0 &&
                product.DiscountPrice.Value < product.Price
                    ? product.DiscountPrice.Value
                    : product.Price),
            "name" => query.OrderBy(product => product.Name),
            _ => query
                .OrderByDescending(product => product.IsFeatured)
                .ThenByDescending(product => product.IsNewArrival)
                .ThenByDescending(product => product.CreatedAt)
        };

        var totalProducts = await query.CountAsync();

        var products = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var model = new ShopViewModel
        {
            Products = products,
            Categories = await context.Categories
                .AsNoTracking()
                .Where(item => item.IsActive)
                .OrderBy(item => item.DisplayOrder)
                .ToListAsync(),
            Search = search,
            Category = category,
            Audience = audience,
            Season = season,
            Occasion = occasion,
            ProductType = productType,
            FitType = fitType,
            Size = size,
            Color = color,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            InStockOnly = inStockOnly,
            SaleOnly = saleOnly,
            NewArrivalsOnly = newArrivalsOnly,
            Sort = sort,
            Page = page,
            PageSize = pageSize,
            TotalProducts = totalProducts
        };

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await context.Products
            .AsNoTracking()
            .Include(item => item.Category)
            .Include(item => item.Variants)
            .FirstOrDefaultAsync(item =>
                item.Id == id &&
                item.IsActive);

        if (product is null)
        {
            return NotFound();
        }

        var reviews = await context.Reviews
            .AsNoTracking()
            .Include(review => review.User)
            .Where(review =>
                review.ProductId == id &&
                review.IsApproved)
            .OrderByDescending(review => review.CreatedAt)
            .ToListAsync();

        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        var canReview = false;
        var hasReviewed = false;

        if (!string.IsNullOrWhiteSpace(userId))
        {
            hasReviewed = await context.Reviews
                .AnyAsync(review =>
                    review.ProductId == id &&
                    review.UserId == userId);

            var hasDeliveredOrder = await context.OrderItems
                .AnyAsync(item =>
                    item.ProductId == id &&
                    item.Order.UserId == userId &&
                    item.Order.Status == OrderStatus.Delivered);

            canReview = hasDeliveredOrder && !hasReviewed;
        }

        var relatedProducts = await context.Products
            .AsNoTracking()
            .Include(item => item.Category)
            .Include(item => item.Variants)
            .Where(item =>
                item.IsActive &&
                item.Id != id &&
                (item.CategoryId == product.CategoryId ||
                 item.Audience == product.Audience ||
                 item.Occasion == product.Occasion))
            .OrderByDescending(item => item.IsFeatured)
            .Take(4)
            .ToListAsync();

        return View(new ProductDetailsViewModel
        {
            Product = product,
            RelatedProducts = relatedProducts,
            Reviews = reviews,
            CanReview = canReview,
            HasReviewed = hasReviewed,
            AverageRating = reviews.Count == 0
                ? 0
                : reviews.Average(review => review.Rating),
            AverageQualityRating = reviews.Count == 0
                ? 0
                : reviews.Average(review =>
                    review.QualityRating)
        });
    }
}