using System.Security.Claims;
using AyoraStyleHub.Data;
using AyoraStyleHub.Models;
using AyoraStyleHub.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AyoraStyleHub.Controllers;

[Authorize]
public class OrdersController(
    ApplicationDbContext context) : Controller
{
    private string UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index(
        OrderStatus? status)
    {
        var query = context.Orders
            .AsNoTracking()
            .Include(order => order.Items)
            .Include(order => order.Payment)
            .Where(order => order.UserId == UserId)
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(order =>
                order.Status == status.Value);
        }

        var orders = await query
            .OrderByDescending(order => order.PlacedAt)
            .ToListAsync();

        return View(new OrdersViewModel
        {
            Orders = orders,
            Status = status
        });
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await context.Orders
            .AsNoTracking()
            .Include(item => item.Items)
            .Include(item => item.Payment)
            .Include(item => item.User)
            .FirstOrDefaultAsync(item =>
                item.Id == id &&
                (item.UserId == UserId ||
                 User.IsInRole("Admin")));

        if (order is null)
        {
            return NotFound();
        }

        return View(new OrderDetailsViewModel
        {
            Order = order
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var order = await context.Orders
            .Include(item => item.Items)
            .Include(item => item.Payment)
            .FirstOrDefaultAsync(item =>
                item.Id == id &&
                item.UserId == UserId);

        if (order is null)
        {
            return NotFound();
        }

        if (order.Status is not
            (OrderStatus.Pending or
             OrderStatus.Confirmed))
        {
            TempData["Error"] =
                "This order can no longer be cancelled.";
            return RedirectToAction(
                nameof(Details),
                new { id });
        }

        foreach (var item in order.Items)
        {
            var product = await context.Products
                .Include(productItem => productItem.Variants)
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

        order.Status = OrderStatus.Cancelled;
        order.CancelledAt = DateTime.UtcNow;
        order.UpdatedAt = DateTime.UtcNow;

        if (order.Payment is not null)
        {
            order.Payment.Status =
                order.Payment.Status == PaymentStatus.Paid
                    ? PaymentStatus.Refunded
                    : PaymentStatus.Failed;
            order.Payment.UpdatedAt = DateTime.UtcNow;
        }

        context.Notifications.Add(new Notification
        {
            UserId = UserId,
            Type = NotificationType.OrderCancelled,
            Title = "Order cancelled",
            Message =
                $"Your order {order.OrderNumber} has been cancelled and stock was restored.",
            LinkUrl = $"/Orders/Details/{order.Id}"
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
                context.Notifications.Add(new Notification
                {
                    UserId = adminId,
                    Type = NotificationType.OrderCancelled,
                    Title = "Customer cancelled an order",
                    Message =
                        $"Order {order.OrderNumber} was cancelled by the customer.",
                    LinkUrl =
                        $"/Orders/Details/{order.Id}"
                });
            }
        }

        await context.SaveChangesAsync();

        TempData["Success"] =
            "Order cancelled and stock restored.";

        return RedirectToAction(
            nameof(Details),
            new { id });
    }
}