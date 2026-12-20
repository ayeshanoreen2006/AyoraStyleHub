using System.Security.Claims;
using AyoraStyleHub.Data;
using AyoraStyleHub.Models;
using AyoraStyleHub.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AyoraStyleHub.Controllers;

[Authorize]
public class CheckoutController(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager) : Controller
{
    private string UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var model = await BuildCartCheckoutAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BuyNow(
        int productId,
        int? productVariantId,
        int quantity = 1,
        string? customerNote = null)
    {
        var product = await context.Products
            .AsNoTracking()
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
                $"Only {variant.StockQuantity} items are available.";
            return RedirectToAction(
                "Details",
                "Shop",
                new { id = productId });
        }

        var model = await BuildBaseCheckoutAsync();
        model.IsBuyNow = true;
        model.Input.IsBuyNow = true;
        model.Input.BuyNowProductId = product.Id;
        model.Input.BuyNowProductVariantId = variant.Id;
        model.Input.BuyNowQuantity = quantity;
        model.Input.BuyNowCustomerNote = customerNote;

        model.Items =
        [
            new CheckoutItemViewModel
            {
                ProductId = product.Id,
                ProductVariantId = variant.Id,
                ProductName = product.Name,
                ProductImageUrl =
                    variant.ImageUrl ?? product.ImageUrl,
                Size = variant.Size,
                Color = variant.Color,
                Quantity = quantity,
                UnitPrice =
                    product.SellingPrice +
                    variant.PriceAdjustment,
                CustomerNote = customerNote
            }
        ];

        return View("Index", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceOrder(
        CheckoutInput input)
    {
        if (!ModelState.IsValid)
        {
            var invalidModel = input.IsBuyNow
                ? await RebuildBuyNowAsync(input)
                : await BuildCartCheckoutAsync();

            invalidModel.Input = input;
            invalidModel.IsBuyNow = input.IsBuyNow;
            return View("Index", invalidModel);
        }

        var strategy = context.Database
            .CreateExecutionStrategy();

        Order? placedOrder = null;
        string? error = null;

        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction =
                await context.Database
                    .BeginTransactionAsync();

            var checkoutItems = new List<
                (Product Product,
                 ProductVariant Variant,
                 int Quantity,
                 string? Note)>();

            if (input.IsBuyNow)
            {
                if (!input.BuyNowProductId.HasValue)
                {
                    error = "Buy Now product was not found.";
                    return;
                }

                var product = await context.Products
                    .Include(item => item.Variants)
                    .FirstOrDefaultAsync(item =>
                        item.Id ==
                        input.BuyNowProductId.Value &&
                        item.IsActive);

                var variant = product?.Variants
                    .FirstOrDefault(item =>
                        item.Id ==
                        input.BuyNowProductVariantId &&
                        item.IsActive);

                if (product is null || variant is null)
                {
                    error =
                        "Selected product or variant is unavailable.";
                    return;
                }

                var quantity = Math.Clamp(
                    input.BuyNowQuantity,
                    product.MinimumOrderQuantity,
                    product.MaximumOrderQuantity);

                checkoutItems.Add((
                    product,
                    variant,
                    quantity,
                    input.BuyNowCustomerNote));
            }
            else
            {
                var cart = await context.Carts
                    .Include(item => item.Items)
                        .ThenInclude(item => item.Product)
                            .ThenInclude(product =>
                                product.Variants)
                    .FirstOrDefaultAsync(item =>
                        item.UserId == UserId);

                if (cart is null || cart.Items.Count == 0)
                {
                    error = "Your shopping bag is empty.";
                    return;
                }

                foreach (var cartItem in cart.Items)
                {
                    var variant = cartItem.Product.Variants
                        .FirstOrDefault(item =>
                            item.Id ==
                            cartItem.ProductVariantId &&
                            item.IsActive);

                    if (!cartItem.Product.IsActive ||
                        variant is null)
                    {
                        error =
                            $"{cartItem.Product.Name} is unavailable.";
                        return;
                    }

                    checkoutItems.Add((
                        cartItem.Product,
                        variant,
                        cartItem.Quantity,
                        cartItem.CustomerNote));
                }
            }

            foreach (var item in checkoutItems)
            {
                if (item.Variant.StockQuantity <
                    item.Quantity)
                {
                    error =
                        $"Only {item.Variant.StockQuantity} items of {item.Product.Name} are available.";
                    return;
                }
            }

            Address? savedAddress = null;

            if (input.AddressId.HasValue)
            {
                savedAddress = await context.Addresses
                    .FirstOrDefaultAsync(address =>
                        address.Id == input.AddressId.Value &&
                        address.UserId == UserId);

                if (savedAddress is null)
                {
                    error =
                        "Selected delivery address was not found.";
                    return;
                }
            }
            else if (input.SaveAddress)
            {
                savedAddress = new Address
                {
                    UserId = UserId,
                    FullName = input.FullName.Trim(),
                    Phone = input.Phone.Trim(),
                    AddressLine1 =
                        input.AddressLine1.Trim(),
                    AddressLine2 =
                        string.IsNullOrWhiteSpace(
                            input.AddressLine2)
                            ? null
                            : input.AddressLine2.Trim(),
                    Area = input.Area,
                    Landmark = input.Landmark,
                    City = input.City.Trim(),
                    Province = input.Province.Trim(),
                    PostalCode = input.PostalCode,
                    Country = "Pakistan",
                    DeliveryInstructions =
                        input.DeliveryInstructions,
                    IsDefault =
                        !await context.Addresses.AnyAsync(
                            address =>
                                address.UserId == UserId)
                };

                context.Addresses.Add(savedAddress);
                await context.SaveChangesAsync();
            }

            var subtotal = checkoutItems.Sum(item =>
                (item.Product.SellingPrice +
                 item.Variant.PriceAdjustment) *
                item.Quantity);

            var deliveryFee =
                subtotal >= 5000 ? 0 : 350;

            var order = new Order
            {
                OrderNumber =
                    $"ASH-{DateTime.UtcNow:yyyyMMdd}-TEMP-{Guid.NewGuid():N}",
                UserId = UserId,
                AddressId = savedAddress?.Id,
                CustomerName = input.FullName.Trim(),
                CustomerPhone = input.Phone.Trim(),
                DeliveryAddressLine1 =
                    input.AddressLine1.Trim(),
                DeliveryAddressLine2 =
                    string.IsNullOrWhiteSpace(
                        input.AddressLine2)
                        ? null
                        : input.AddressLine2.Trim(),
                Area = input.Area,
                Landmark = input.Landmark,
                City = input.City.Trim(),
                Province = input.Province.Trim(),
                PostalCode = input.PostalCode,
                Subtotal = subtotal,
                DeliveryFee = deliveryFee,
                Discount = 0,
                TotalAmount = subtotal + deliveryFee,
                Status = OrderStatus.Pending,
                CustomerNotes = input.CustomerNotes,
                DeliveryInstructions =
                    input.DeliveryInstructions,
                PlacedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            foreach (var item in checkoutItems)
            {
                var unitPrice =
                    item.Product.SellingPrice +
                    item.Variant.PriceAdjustment;

                order.Items.Add(new OrderItem
                {
                    ProductId = item.Product.Id,
                    ProductVariantId = item.Variant.Id,
                    ProductSku = item.Variant.Sku,
                    ProductName = item.Product.Name,
                    ProductImageUrl =
                        item.Variant.ImageUrl ??
                        item.Product.ImageUrl,
                    Size = item.Variant.Size,
                    Color = item.Variant.Color,
                    UnitPrice = unitPrice,
                    Quantity = item.Quantity,
                    CustomerNote = item.Note
                });

                item.Variant.StockQuantity -= item.Quantity;
                item.Product.StockQuantity = Math.Max(
                    0,
                    item.Product.StockQuantity -
                    item.Quantity);
                item.Product.UpdatedAt = DateTime.UtcNow;
            }

            order.Payment = new Payment
            {
                Method = PaymentMethod.CashOnDelivery,
                Status = PaymentStatus.Pending,
                Amount = order.TotalAmount
            };

            context.Orders.Add(order);
            await context.SaveChangesAsync();

            order.OrderNumber =
                $"ASH-{DateTime.UtcNow:yyyyMMdd}-{order.Id:D4}";

            context.Notifications.Add(new Notification
            {
                UserId = UserId,
                Type = NotificationType.OrderPlaced,
                Title = "Order placed successfully",
                Message =
                    $"Your AyoraStyleHub order {order.OrderNumber} has been placed.",
                LinkUrl =
                    $"/Orders/Details/{order.Id}"
            });

            var adminRoleId = await context.Roles
                .Where(role => role.Name == "Admin")
                .Select(role => role.Id)
                .FirstOrDefaultAsync();

            if (!string.IsNullOrWhiteSpace(adminRoleId))
            {
                var adminIds = await context.UserRoles
                    .Where(userRole =>
                        userRole.RoleId == adminRoleId)
                    .Select(userRole => userRole.UserId)
                    .ToListAsync();

                foreach (var adminId in adminIds)
                {
                    context.Notifications.Add(
                        new Notification
                        {
                            UserId = adminId,
                            Type =
                                NotificationType.OrderPlaced,
                            Title = "New fashion order",
                            Message =
                                $"Order {order.OrderNumber} was placed for Rs. {order.TotalAmount:N0}.",
                            LinkUrl =
                                $"/Orders/Details/{order.Id}"
                        });
                }
            }

            if (!input.IsBuyNow)
            {
                var cartItems = await context.CartItems
                    .Where(item =>
                        item.Cart.UserId == UserId)
                    .ToListAsync();

                context.CartItems.RemoveRange(cartItems);
            }

            await context.SaveChangesAsync();
            await transaction.CommitAsync();

            placedOrder = order;
        });

        if (placedOrder is null)
        {
            TempData["Error"] =
                error ?? "Order could not be placed.";
            return RedirectToAction(
                "Index",
                input.IsBuyNow ? "Shop" : "Cart");
        }

        TempData["Success"] =
            $"Order {placedOrder.OrderNumber} placed successfully. Please keep Rs. {placedOrder.TotalAmount:N0} ready for Cash on Delivery.";

        return RedirectToAction(
            "Details",
            "Orders",
            new { id = placedOrder.Id });
    }

    private async Task<CheckoutViewModel>
        BuildCartCheckoutAsync()
    {
        var model = await BuildBaseCheckoutAsync();

        var cart = await context.Carts
            .AsNoTracking()
            .Include(item => item.Items)
                .ThenInclude(item => item.Product)
            .Include(item => item.Items)
                .ThenInclude(item => item.ProductVariant)
            .FirstOrDefaultAsync(item =>
                item.UserId == UserId);

        model.Items = cart?.Items
            .Select(item => new CheckoutItemViewModel
            {
                ProductId = item.ProductId,
                ProductVariantId =
                    item.ProductVariantId,
                ProductName = item.Product.Name,
                ProductImageUrl =
                    item.ProductVariant?.ImageUrl ??
                    item.Product.ImageUrl,
                Size = item.ProductVariant?.Size,
                Color = item.ProductVariant?.Color,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                CustomerNote = item.CustomerNote
            })
            .ToList() ?? [];

        return model;
    }

    private async Task<CheckoutViewModel>
        RebuildBuyNowAsync(CheckoutInput input)
    {
        var model = await BuildBaseCheckoutAsync();

        if (!input.BuyNowProductId.HasValue)
        {
            return model;
        }

        var product = await context.Products
            .AsNoTracking()
            .Include(item => item.Variants)
            .FirstOrDefaultAsync(item =>
                item.Id == input.BuyNowProductId.Value);

        var variant = product?.Variants.FirstOrDefault(
            item =>
                item.Id ==
                input.BuyNowProductVariantId);

        if (product is not null && variant is not null)
        {
            model.Items =
            [
                new CheckoutItemViewModel
                {
                    ProductId = product.Id,
                    ProductVariantId = variant.Id,
                    ProductName = product.Name,
                    ProductImageUrl =
                        variant.ImageUrl ??
                        product.ImageUrl,
                    Size = variant.Size,
                    Color = variant.Color,
                    Quantity = input.BuyNowQuantity,
                    UnitPrice =
                        product.SellingPrice +
                        variant.PriceAdjustment,
                    CustomerNote =
                        input.BuyNowCustomerNote
                }
            ];
        }

        return model;
    }

    private async Task<CheckoutViewModel>
        BuildBaseCheckoutAsync()
    {
        var user = await userManager.FindByIdAsync(UserId);

        var addresses = await context.Addresses
            .AsNoTracking()
            .Where(address => address.UserId == UserId)
            .OrderByDescending(address => address.IsDefault)
            .ThenByDescending(address => address.CreatedAt)
            .ToListAsync();

        var defaultAddress = addresses.FirstOrDefault();

        return new CheckoutViewModel
        {
            Addresses = addresses,
            Input = new CheckoutInput
            {
                AddressId = defaultAddress?.Id,
                FullName =
                    defaultAddress?.FullName ??
                    user?.FullName ??
                    string.Empty,
                Phone =
                    defaultAddress?.Phone ??
                    user?.PhoneNumber ??
                    string.Empty,
                AddressLine1 =
                    defaultAddress?.AddressLine1 ??
                    string.Empty,
                AddressLine2 =
                    defaultAddress?.AddressLine2,
                Area = defaultAddress?.Area,
                Landmark = defaultAddress?.Landmark,
                City =
                    defaultAddress?.City ?? "Burewala",
                Province =
                    defaultAddress?.Province ?? "Punjab",
                PostalCode = defaultAddress?.PostalCode,
                DeliveryInstructions =
                    defaultAddress?.DeliveryInstructions
            }
        };
    }
}