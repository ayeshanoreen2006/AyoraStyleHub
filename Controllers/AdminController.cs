using System.Text.RegularExpressions;
using AyoraStyleHub.Data;
using AyoraStyleHub.Models;
using AyoraStyleHub.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AyoraStyleHub.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager,
    IWebHostEnvironment environment) : Controller
{
    public async Task<IActionResult> Index()
    {
        var deliveredOrders = context.Orders
            .Where(order =>
                order.Status == OrderStatus.Delivered);

        var model = new AdminDashboardViewModel
        {
            TotalCustomers = await context.Users
                .CountAsync(),
            TotalProducts = await context.Products
                .CountAsync(),
            TotalCategories = await context.Categories
                .CountAsync(),
            TotalVariants = await context.ProductVariants
                .CountAsync(),
            TotalOrders = await context.Orders
                .CountAsync(),
            PendingOrders = await context.Orders
                .CountAsync(order =>
                    order.Status == OrderStatus.Pending),
            TotalSales = await deliveredOrders
                .SumAsync(order =>
                    (decimal?)order.TotalAmount) ?? 0,
            RecentOrders = await context.Orders
                .AsNoTracking()
                .Include(order => order.User)
                .Include(order => order.Items)
                .OrderByDescending(order => order.PlacedAt)
                .Take(8)
                .ToListAsync(),
            LowStockProducts = await context.Products
                .AsNoTracking()
                .Include(product => product.Category)
                .Include(product => product.Variants)
                .Where(product =>
                    product.IsActive &&
                    product.StockQuantity <= 10)
                .OrderBy(product => product.StockQuantity)
                .Take(8)
                .ToListAsync(),
            LowStockVariants = await context.ProductVariants
                .AsNoTracking()
                .Include(variant => variant.Product)
                .Where(variant =>
                    variant.IsActive &&
                    variant.StockQuantity <= 3)
                .OrderBy(variant => variant.StockQuantity)
                .Take(10)
                .ToListAsync(),
            TopProducts = await context.OrderItems
                .Where(item =>
                    item.Order.Status ==
                    OrderStatus.Delivered)
                .GroupBy(item => item.ProductName)
                .Select(group => new TopProductViewModel
                {
                    ProductName = group.Key,
                    QuantitySold =
                        group.Sum(item => item.Quantity),
                    Sales = group.Sum(item =>
                        item.UnitPrice * item.Quantity)
                })
                .OrderByDescending(item => item.Sales)
                .Take(5)
                .ToListAsync(),
            OrderStatusCounts = await context.Orders
                .GroupBy(order => order.Status)
                .Select(group => new
                {
                    Status = group.Key,
                    Count = group.Count()
                })
                .ToDictionaryAsync(
                    item => item.Status,
                    item => item.Count)
        };

        return View(model);
    }

    public async Task<IActionResult> Products(
        string? search)
    {
        var query = context.Products
            .AsNoTracking()
            .Include(product => product.Category)
            .Include(product => product.Variants)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();

            query = query.Where(product =>
                product.Name.ToLower().Contains(term) ||
                product.Sku.ToLower().Contains(term) ||
                product.Category.Name
                    .ToLower()
                    .Contains(term));
        }

        return View(new AdminProductsViewModel
        {
            Products = await query
                .OrderByDescending(product =>
                    product.CreatedAt)
                .ToListAsync(),
            Search = search
        });
    }

    public async Task<IActionResult> CreateProduct()
    {
        return View("ProductForm", new ProductFormViewModel
        {
            Categories = await GetCategoriesAsync()
        });
    }

    public async Task<IActionResult> EditProduct(int id)
    {
        var product = await context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id);

        if (product is null)
        {
            return NotFound();
        }

        return View("ProductForm", new ProductFormViewModel
        {
            Id = product.Id,
            Sku = product.Sku,
            Name = product.Name,
            Slug = product.Slug,
            Brand = product.Brand,
            ShortDescription = product.ShortDescription,
            Description = product.Description,
            Price = product.Price,
            DiscountPrice = product.DiscountPrice,
            StockQuantity = product.StockQuantity,
            ImageUrl = product.ImageUrl,
            CategoryId = product.CategoryId,
            Audience = product.Audience,
            Season = product.Season,
            Occasion = product.Occasion,
            ProductType = product.ProductType,
            FitType = product.FitType,
            FabricOrMaterial = product.FabricOrMaterial,
            CareInstructions = product.CareInstructions,
            SizeGuide = product.SizeGuide,
            IsNewArrival = product.IsNewArrival,
            IsSale = product.IsSale,
            SaleEndsAt = product.SaleEndsAt,
            MinimumOrderQuantity =
                product.MinimumOrderQuantity,
            MaximumOrderQuantity =
                product.MaximumOrderQuantity,
            IsActive = product.IsActive,
            IsFeatured = product.IsFeatured,
            Categories = await GetCategoriesAsync()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveProduct(
        ProductFormViewModel model)
    {
        model.Categories = await GetCategoriesAsync();

        if (model.DiscountPrice.HasValue &&
            model.DiscountPrice.Value >= model.Price)
        {
            ModelState.AddModelError(
                nameof(model.DiscountPrice),
                "Discount price must be less than regular price.");
        }

        if (model.MaximumOrderQuantity <
            model.MinimumOrderQuantity)
        {
            ModelState.AddModelError(
                nameof(model.MaximumOrderQuantity),
                "Maximum quantity cannot be less than minimum quantity.");
        }

        var slug = CreateSlug(
            string.IsNullOrWhiteSpace(model.Slug)
                ? model.Name
                : model.Slug);

        var skuExists = await context.Products.AnyAsync(
            product =>
                product.Sku == model.Sku &&
                (!model.Id.HasValue ||
                 product.Id != model.Id.Value));

        if (skuExists)
        {
            ModelState.AddModelError(
                nameof(model.Sku),
                "This SKU is already used.");
        }

        var slugExists = await context.Products.AnyAsync(
            product =>
                product.Slug == slug &&
                (!model.Id.HasValue ||
                 product.Id != model.Id.Value));

        if (slugExists)
        {
            ModelState.AddModelError(
                nameof(model.Slug),
                "This slug is already used.");
        }

        if (!ModelState.IsValid)
        {
            return View("ProductForm", model);
        }

        Product product;
        var isNew = !model.Id.HasValue;

        if (model.Id.HasValue)
        {
            var existingProduct = await context.Products
                .Include(item => item.Variants)
                .FirstOrDefaultAsync(item =>
                    item.Id == model.Id.Value);

            if (existingProduct is null)
            {
                return NotFound();
            }

            product = existingProduct;
        }
        else
        {
            product = new Product();
            context.Products.Add(product);
        }

        if (model.ImageFile is not null)
        {
            var imageUrl = await SaveImageAsync(
                model.ImageFile,
                "products");

            if (imageUrl is null)
            {
                ModelState.AddModelError(
                    nameof(model.ImageFile),
                    "Upload a JPG, JPEG, PNG, or WEBP image up to 5 MB.");
                return View("ProductForm", model);
            }

            model.ImageUrl = imageUrl;
        }

        product.Sku = model.Sku.Trim();
        product.Name = model.Name.Trim();
        product.Slug = slug;
        product.Brand = model.Brand;
        product.ShortDescription =
            model.ShortDescription;
        product.Description = model.Description;
        product.Price = model.Price;
        product.DiscountPrice =
            model.DiscountPrice is > 0
                ? model.DiscountPrice
                : null;
        product.StockQuantity =
            product.Variants.Count > 0
                ? product.Variants
                    .Where(variant => variant.IsActive)
                    .Sum(variant => variant.StockQuantity)
                : model.StockQuantity;
        product.ImageUrl = model.ImageUrl;
        product.CategoryId = model.CategoryId;
        product.Audience = model.Audience;
        product.Season = model.Season;
        product.Occasion = model.Occasion;
        product.ProductType = model.ProductType;
        product.FitType = model.FitType;
        product.FabricOrMaterial =
            model.FabricOrMaterial;
        product.CareInstructions =
            model.CareInstructions;
        product.SizeGuide = model.SizeGuide;
        product.IsNewArrival = model.IsNewArrival;
        product.IsSale =
            model.IsSale &&
            product.DiscountPrice.HasValue;
        product.SaleEndsAt = model.SaleEndsAt;
        product.MinimumOrderQuantity =
            model.MinimumOrderQuantity;
        product.MaximumOrderQuantity =
            model.MaximumOrderQuantity;
        product.IsActive = model.IsActive;
        product.IsFeatured = model.IsFeatured;
        product.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        if (product.IsActive &&
            (product.IsSale || product.IsNewArrival))
        {
            await NotifyInterestedCustomersAsync(product);
            await context.SaveChangesAsync();
        }

        TempData["Success"] = isNew
            ? "Product created successfully."
            : "Product updated successfully.";

        return RedirectToAction(nameof(Products));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleProduct(
        int id)
    {
        var product = await context.Products
            .FirstOrDefaultAsync(item => item.Id == id);

        if (product is null)
        {
            return NotFound();
        }

        product.IsActive = !product.IsActive;
        product.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();

        TempData["Success"] = product.IsActive
            ? "Product activated."
            : "Product deactivated.";

        return RedirectToAction(nameof(Products));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProduct(
        int id)
    {
        var product = await context.Products
            .FirstOrDefaultAsync(item => item.Id == id);

        if (product is null)
        {
            return NotFound();
        }

        var hasOrders = await context.OrderItems
            .AnyAsync(item => item.ProductId == id);

        if (hasOrders)
        {
            product.IsActive = false;
            product.UpdatedAt = DateTime.UtcNow;
            await context.SaveChangesAsync();

            TempData["Error"] =
                "Product has orders, so it was deactivated instead of deleted.";
            return RedirectToAction(nameof(Products));
        }

        context.Products.Remove(product);
        await context.SaveChangesAsync();

        TempData["Success"] = "Product deleted.";
        return RedirectToAction(nameof(Products));
    }

    public async Task<IActionResult> Categories(
        string? search)
    {
        var query = context.Categories
            .AsNoTracking()
            .Include(category => category.Products)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(category =>
                category.Name.ToLower().Contains(term));
        }

        return View(new AdminCategoriesViewModel
        {
            Categories = await query
                .OrderBy(category =>
                    category.DisplayOrder)
                .ToListAsync(),
            Search = search
        });
    }

    public IActionResult CreateCategory()
    {
        return View(
            "CategoryForm",
            new CategoryFormViewModel());
    }

    public async Task<IActionResult> EditCategory(int id)
    {
        var category = await context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id);

        if (category is null)
        {
            return NotFound();
        }

        return View("CategoryForm", new CategoryFormViewModel
        {
            Id = category.Id,
            Name = category.Name,
            Slug = category.Slug,
            Description = category.Description,
            ImageUrl = category.ImageUrl,
            IconClass = category.IconClass,
            ThemeColor = category.ThemeColor,
            Audience = category.Audience,
            DisplayOrder = category.DisplayOrder,
            IsActive = category.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveCategory(
        CategoryFormViewModel model)
    {
        var slug = CreateSlug(
            string.IsNullOrWhiteSpace(model.Slug)
                ? model.Name
                : model.Slug);

        var slugExists = await context.Categories.AnyAsync(
            category =>
                category.Slug == slug &&
                (!model.Id.HasValue ||
                 category.Id != model.Id.Value));

        if (slugExists)
        {
            ModelState.AddModelError(
                nameof(model.Slug),
                "This category slug is already used.");
        }

        if (!ModelState.IsValid)
        {
            return View("CategoryForm", model);
        }

        Category category;

        if (model.Id.HasValue)
        {
            var existingCategory = await context.Categories
                .FirstOrDefaultAsync(item =>
                    item.Id == model.Id.Value);

            if (existingCategory is null)
            {
                return NotFound();
            }

            category = existingCategory;
        }
        else
        {
            category = new Category();
            context.Categories.Add(category);
        }

        if (model.ImageFile is not null)
        {
            var imageUrl = await SaveImageAsync(
                model.ImageFile,
                "categories");

            if (imageUrl is null)
            {
                ModelState.AddModelError(
                    nameof(model.ImageFile),
                    "Upload a JPG, JPEG, PNG, or WEBP image up to 5 MB.");
                return View("CategoryForm", model);
            }

            model.ImageUrl = imageUrl;
        }

        category.Name = model.Name.Trim();
        category.Slug = slug;
        category.Description = model.Description;
        category.ImageUrl = model.ImageUrl;
        category.IconClass =
            string.IsNullOrWhiteSpace(model.IconClass)
                ? "bi-bag-heart"
                : model.IconClass;
        category.ThemeColor = model.ThemeColor;
        category.Audience = model.Audience;
        category.DisplayOrder = model.DisplayOrder;
        category.IsActive = model.IsActive;

        await context.SaveChangesAsync();

        TempData["Success"] =
            "Category saved successfully.";

        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(
        int id)
    {
        var category = await context.Categories
            .Include(item => item.Products)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (category is null)
        {
            return NotFound();
        }

        if (category.Products.Count > 0)
        {
            TempData["Error"] =
                "Category has products and cannot be deleted.";
            return RedirectToAction(nameof(Categories));
        }

        context.Categories.Remove(category);
        await context.SaveChangesAsync();

        TempData["Success"] = "Category deleted.";
        return RedirectToAction(nameof(Categories));
    }

    public async Task<IActionResult> Variants(
        int productId)
    {
        var product = await context.Products
            .AsNoTracking()
            .Include(item => item.Category)
            .FirstOrDefaultAsync(item =>
                item.Id == productId);

        if (product is null)
        {
            return NotFound();
        }

        var variants = await context.ProductVariants
            .AsNoTracking()
            .Where(variant =>
                variant.ProductId == productId)
            .OrderBy(variant => variant.Size)
            .ThenBy(variant => variant.Color)
            .ToListAsync();

        return View(new AdminVariantsViewModel
        {
            Product = product,
            Variants = variants
        });
    }

    public async Task<IActionResult> CreateVariant(
        int productId)
    {
        var product = await context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(item =>
                item.Id == productId);

        if (product is null)
        {
            return NotFound();
        }

        return View("VariantForm", new VariantFormViewModel
        {
            ProductId = product.Id,
            ProductName = product.Name,
            Sku = $"{product.Sku}-NEW"
        });
    }

    public async Task<IActionResult> EditVariant(int id)
    {
        var variant = await context.ProductVariants
            .AsNoTracking()
            .Include(item => item.Product)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (variant is null)
        {
            return NotFound();
        }

        return View("VariantForm", new VariantFormViewModel
        {
            Id = variant.Id,
            ProductId = variant.ProductId,
            ProductName = variant.Product.Name,
            Sku = variant.Sku,
            Size = variant.Size,
            Color = variant.Color,
            ColorHex = variant.ColorHex,
            StockQuantity = variant.StockQuantity,
            PriceAdjustment = variant.PriceAdjustment,
            ImageUrl = variant.ImageUrl,
            IsActive = variant.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveVariant(
        VariantFormViewModel model)
    {
        var product = await context.Products
            .Include(item => item.Variants)
            .FirstOrDefaultAsync(item =>
                item.Id == model.ProductId);

        if (product is null)
        {
            return NotFound();
        }

        model.ProductName = product.Name;

        var skuExists = await context.ProductVariants
            .AnyAsync(variant =>
                variant.Sku == model.Sku &&
                (!model.Id.HasValue ||
                 variant.Id != model.Id.Value));

        if (skuExists)
        {
            ModelState.AddModelError(
                nameof(model.Sku),
                "This variant SKU is already used.");
        }

        if (!ModelState.IsValid)
        {
            return View("VariantForm", model);
        }

        ProductVariant variant;

        if (model.Id.HasValue)
        {
            var existingVariant =
                await context.ProductVariants
                    .FirstOrDefaultAsync(item =>
                        item.Id == model.Id.Value);

            if (existingVariant is null)
            {
                return NotFound();
            }

            variant = existingVariant;
        }
        else
        {
            variant = new ProductVariant
            {
                ProductId = product.Id
            };
            context.ProductVariants.Add(variant);
        }

        if (model.ImageFile is not null)
        {
            var imageUrl = await SaveImageAsync(
                model.ImageFile,
                "products");

            if (imageUrl is null)
            {
                ModelState.AddModelError(
                    nameof(model.ImageFile),
                    "Upload a JPG, JPEG, PNG, or WEBP image up to 5 MB.");
                return View("VariantForm", model);
            }

            model.ImageUrl = imageUrl;
        }

        variant.Sku = model.Sku.Trim();
        variant.Size = model.Size;
        variant.Color = model.Color;
        variant.ColorHex = model.ColorHex;
        variant.StockQuantity = model.StockQuantity;
        variant.PriceAdjustment =
            model.PriceAdjustment;
        variant.ImageUrl = model.ImageUrl;
        variant.IsActive = model.IsActive;

        await context.SaveChangesAsync();

        product.StockQuantity = await context.ProductVariants
            .Where(item =>
                item.ProductId == product.Id &&
                item.IsActive)
            .SumAsync(item => item.StockQuantity);
        product.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();

        TempData["Success"] =
            "Product variant saved successfully.";

        return RedirectToAction(
            nameof(Variants),
            new { productId = product.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteVariant(
        int id)
    {
        var variant = await context.ProductVariants
            .FirstOrDefaultAsync(item => item.Id == id);

        if (variant is null)
        {
            return NotFound();
        }

        var productId = variant.ProductId;

        var hasOrders = await context.OrderItems
            .AnyAsync(item =>
                item.ProductVariantId == id);

        if (hasOrders)
        {
            variant.IsActive = false;
            await context.SaveChangesAsync();

            TempData["Error"] =
                "Variant has orders, so it was deactivated instead of deleted.";
        }
        else
        {
            context.ProductVariants.Remove(variant);
            await context.SaveChangesAsync();
            TempData["Success"] = "Variant deleted.";
        }

        var product = await context.Products
            .FirstOrDefaultAsync(item =>
                item.Id == productId);

        if (product is not null)
        {
            product.StockQuantity =
                await context.ProductVariants
                    .Where(item =>
                        item.ProductId == productId &&
                        item.IsActive)
                    .SumAsync(item => item.StockQuantity);
            product.UpdatedAt = DateTime.UtcNow;
            await context.SaveChangesAsync();
        }

        return RedirectToAction(
            nameof(Variants),
            new { productId });
    }

    public async Task<IActionResult> Orders(
        string? search,
        OrderStatus? status)
    {
        var query = context.Orders
            .AsNoTracking()
            .Include(order => order.User)
            .Include(order => order.Items)
            .Include(order => order.Payment)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();

            query = query.Where(order =>
                order.OrderNumber.ToLower().Contains(term) ||
                order.CustomerName.ToLower().Contains(term) ||
                order.CustomerPhone.Contains(term) ||
                order.User.Email!.ToLower().Contains(term));
        }

        if (status.HasValue)
        {
            query = query.Where(order =>
                order.Status == status.Value);
        }

        return View(new AdminOrdersViewModel
        {
            Orders = await query
                .OrderByDescending(order => order.PlacedAt)
                .ToListAsync(),
            Search = search,
            Status = status
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateOrderStatus(
        int id,
        OrderStatus status)
    {
        var order = await context.Orders
            .Include(item => item.Items)
            .Include(item => item.Payment)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (order is null)
        {
            return NotFound();
        }

        if (order.Status == OrderStatus.Cancelled &&
            status != OrderStatus.Cancelled)
        {
            TempData["Error"] =
                "Cancelled orders cannot be reopened.";
            return RedirectToAction(nameof(Orders));
        }

        if (order.Status != OrderStatus.Cancelled &&
            status == OrderStatus.Cancelled)
        {
            await RestoreOrderStockAsync(order);
            order.CancelledAt = DateTime.UtcNow;

            if (order.Payment is not null)
            {
                order.Payment.Status =
                    order.Payment.Status ==
                    PaymentStatus.Paid
                        ? PaymentStatus.Refunded
                        : PaymentStatus.Failed;
            }
        }

        order.Status = status;
        order.UpdatedAt = DateTime.UtcNow;

        if (status == OrderStatus.Packed)
        {
            order.PackedAt = DateTime.UtcNow;
        }

        if (status == OrderStatus.Delivered)
        {
            order.DeliveredAt = DateTime.UtcNow;

            if (order.Payment is not null)
            {
                order.Payment.Status = PaymentStatus.Paid;
                order.Payment.PaidAt = DateTime.UtcNow;
                order.Payment.UpdatedAt = DateTime.UtcNow;
            }
        }

        context.Notifications.Add(new Notification
        {
            UserId = order.UserId,
            Type = status == OrderStatus.Cancelled
                ? NotificationType.OrderCancelled
                : NotificationType.OrderStatusChanged,
            Title = "Order status updated",
            Message =
                $"Your order {order.OrderNumber} is now {status}.",
            LinkUrl = $"/Orders/Details/{order.Id}"
        });

        await context.SaveChangesAsync();

        TempData["Success"] =
            $"Order {order.OrderNumber} updated to {status}.";

        return RedirectToAction(nameof(Orders));
    }

    public async Task<IActionResult> Customers(
        string? search)
    {
        var users = await context.Users
            .AsNoTracking()
            .Include(user => user.CustomerProfile)
            .OrderByDescending(user => user.CreatedAt)
            .ToListAsync();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            users = users
                .Where(user =>
                    user.FullName.ToLower().Contains(term) ||
                    (user.Email != null &&
                     user.Email.ToLower().Contains(term)) ||
                    (user.PhoneNumber != null &&
                     user.PhoneNumber.Contains(term)))
                .ToList();
        }

        var customers = new List<AdminCustomerViewModel>();

        foreach (var user in users)
        {
            var orders = await context.Orders
                .AsNoTracking()
                .Where(order => order.UserId == user.Id)
                .ToListAsync();

            customers.Add(new AdminCustomerViewModel
            {
                User = user,
                Profile = user.CustomerProfile,
                OrderCount = orders.Count,
                TotalSpent = orders
                    .Where(order =>
                        order.Status ==
                        OrderStatus.Delivered)
                    .Sum(order => order.TotalAmount),
                LastOrderAt = orders.Count == 0
                    ? null
                    : orders.Max(order => order.PlacedAt),
                IsLocked =
                    user.LockoutEnd.HasValue &&
                    user.LockoutEnd.Value >
                    DateTimeOffset.UtcNow
            });
        }

        return View(new AdminCustomersViewModel
        {
            Customers = customers,
            Search = search
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleCustomerLock(
        string id)
    {
        var user = await userManager.FindByIdAsync(id);

        if (user is null)
        {
            return NotFound();
        }

        if (await userManager.IsInRoleAsync(user, "Admin"))
        {
            TempData["Error"] =
                "Admin accounts cannot be locked from this page.";
            return RedirectToAction(nameof(Customers));
        }

        var isLocked =
            user.LockoutEnd.HasValue &&
            user.LockoutEnd.Value >
            DateTimeOffset.UtcNow;

        await userManager.SetLockoutEnabledAsync(
            user,
            true);

        await userManager.SetLockoutEndDateAsync(
            user,
            isLocked
                ? null
                : DateTimeOffset.UtcNow.AddYears(100));

        TempData["Success"] = isLocked
            ? "Customer account unlocked."
            : "Customer account locked.";

        return RedirectToAction(nameof(Customers));
    }

    public async Task<IActionResult> Reviews(
        string? search,
        bool? approved)
    {
        var query = context.Reviews
            .AsNoTracking()
            .Include(review => review.Product)
            .Include(review => review.User)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();

            query = query.Where(review =>
                review.Product.Name.ToLower().Contains(term) ||
                review.User.FullName.ToLower().Contains(term) ||
                review.Title.ToLower().Contains(term));
        }

        if (approved.HasValue)
        {
            query = query.Where(review =>
                review.IsApproved == approved.Value);
        }

        return View(new AdminReviewsViewModel
        {
            Reviews = await query
                .OrderByDescending(review =>
                    review.CreatedAt)
                .ToListAsync(),
            Search = search,
            Approved = approved
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleReviewApproval(
        int id)
    {
        var review = await context.Reviews
            .Include(item => item.Product)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (review is null)
        {
            return NotFound();
        }

        review.IsApproved = !review.IsApproved;
        review.UpdatedAt = DateTime.UtcNow;

        if (review.IsApproved)
        {
            context.Notifications.Add(new Notification
            {
                UserId = review.UserId,
                Type = NotificationType.ReviewApproved,
                Title = "Review approved",
                Message =
                    $"Your review for {review.Product.Name} is now visible.",
                LinkUrl =
                    $"/Shop/Details/{review.ProductId}"
            });
        }

        await context.SaveChangesAsync();

        TempData["Success"] = review.IsApproved
            ? "Review approved."
            : "Review hidden.";

        return RedirectToAction(nameof(Reviews));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteReview(
        int id)
    {
        var review = await context.Reviews
            .FirstOrDefaultAsync(item => item.Id == id);

        if (review is null)
        {
            return NotFound();
        }

        context.Reviews.Remove(review);
        await context.SaveChangesAsync();

        TempData["Success"] = "Review deleted.";
        return RedirectToAction(nameof(Reviews));
    }

    public async Task<IActionResult> Reports()
    {
        var deliveredItems = await context.OrderItems
            .AsNoTracking()
            .Include(item => item.Order)
            .Include(item => item.Product)
                .ThenInclude(product => product.Category)
            .Where(item =>
                item.Order.Status ==
                OrderStatus.Delivered)
            .ToListAsync();

        var deliveredOrders = await context.Orders
            .AsNoTracking()
            .Where(order =>
                order.Status == OrderStatus.Delivered)
            .ToListAsync();

        var model = new AdminReportsViewModel
        {
            TotalOrders = await context.Orders.CountAsync(),
            TotalSales =
                deliveredOrders.Sum(order =>
                    order.TotalAmount),
            AverageOrderValue =
                deliveredOrders.Count == 0
                    ? 0
                    : deliveredOrders.Average(order =>
                        order.TotalAmount),
            ProductSales = deliveredItems
                .GroupBy(item => item.ProductName)
                .Select(group =>
                    new TopProductViewModel
                    {
                        ProductName = group.Key,
                        QuantitySold =
                            group.Sum(item => item.Quantity),
                        Sales = group.Sum(item =>
                            item.UnitPrice * item.Quantity)
                    })
                .OrderByDescending(item => item.Sales)
                .ToList(),
            CategorySales = deliveredItems
                .GroupBy(item =>
                    item.Product.Category.Name)
                .ToDictionary(
                    group => group.Key,
                    group => group.Sum(item =>
                        item.UnitPrice * item.Quantity)),
            AudienceSales = deliveredItems
                .GroupBy(item =>
                    item.Product.Audience.ToString())
                .ToDictionary(
                    group => group.Key,
                    group => group.Sum(item =>
                        item.UnitPrice * item.Quantity)),
            OrderStatusCounts = await context.Orders
                .GroupBy(order => order.Status)
                .Select(group => new
                {
                    Status = group.Key,
                    Count = group.Count()
                })
                .ToDictionaryAsync(
                    item => item.Status,
                    item => item.Count)
        };

        return View(model);
    }

    private async Task<List<Category>>
        GetCategoriesAsync()
    {
        return await context.Categories
            .AsNoTracking()
            .OrderBy(category => category.DisplayOrder)
            .ToListAsync();
    }

    private async Task RestoreOrderStockAsync(Order order)
    {
        foreach (var item in order.Items)
        {
            var product = await context.Products
                .Include(productItem =>
                    productItem.Variants)
                .FirstOrDefaultAsync(productItem =>
                    productItem.Id == item.ProductId);

            if (product is null)
            {
                continue;
            }

            var variant = product.Variants
                .FirstOrDefault(productVariant =>
                    productVariant.Id ==
                    item.ProductVariantId);

            if (variant is not null)
            {
                variant.StockQuantity += item.Quantity;
            }

            product.StockQuantity += item.Quantity;
            product.UpdatedAt = DateTime.UtcNow;
        }
    }

    private async Task NotifyInterestedCustomersAsync(
        Product product)
    {
        var wishlistUserIds = product.IsSale
            ? await context.WishlistItems
                .Where(item =>
                    item.ProductId == product.Id &&
                    item.NotifyWhenOnSale)
                .Select(item => item.UserId)
                .ToListAsync()
            : [];

        var profileUserIds = await context.CustomerProfiles
            .Where(profile =>
                (product.IsSale &&
                 profile.WantsSaleAlerts) ||
                (product.IsNewArrival &&
                 profile.WantsNewArrivalAlerts))
            .Select(profile => profile.UserId)
            .ToListAsync();

        var userIds = wishlistUserIds
            .Concat(profileUserIds)
            .Distinct()
            .ToList();

        foreach (var userId in userIds)
        {
            context.Notifications.Add(new Notification
            {
                UserId = userId,
                Type = product.IsSale
                    ? NotificationType.SaleAlert
                    : NotificationType.NewArrival,
                Title = product.IsSale
                    ? "Sale alert"
                    : "New arrival",
                Message = product.IsSale
                    ? $"{product.Name} is now on sale for Rs. {product.SellingPrice:N0}."
                    : $"{product.Name} has just arrived at AyoraStyleHub.",
                LinkUrl = $"/Shop/Details/{product.Id}"
            });
        }
    }

    private async Task<string?> SaveImageAsync(
        IFormFile image,
        string folderName)
    {
        var allowedExtensions = new[]
        {
            ".jpg",
            ".jpeg",
            ".png",
            ".webp"
        };

        var extension = Path.GetExtension(
            image.FileName).ToLowerInvariant();

        if (!allowedExtensions.Contains(extension) ||
            image.Length == 0 ||
            image.Length > 5 * 1024 * 1024)
        {
            return null;
        }

        var folder = Path.Combine(
            environment.WebRootPath,
            "images",
            folderName);

        Directory.CreateDirectory(folder);

        var fileName =
            $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(folder, fileName);

        await using var stream =
            new FileStream(filePath, FileMode.Create);
        await image.CopyToAsync(stream);

        return $"/images/{folderName}/{fileName}";
    }

    private static string CreateSlug(string value)
    {
        var slug = value.Trim().ToLowerInvariant();
        slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");
        slug = Regex.Replace(slug, @"\s+", "-");
        slug = Regex.Replace(slug, @"-+", "-");
        return slug.Trim('-');
    }
}