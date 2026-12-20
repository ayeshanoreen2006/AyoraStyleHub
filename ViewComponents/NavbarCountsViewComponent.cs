using System.Security.Claims;
using AyoraStyleHub.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AyoraStyleHub.ViewComponents;

public class NavbarCountsViewComponent(
    ApplicationDbContext context) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var userId = UserClaimsPrincipal
            .FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return View(new NavbarCountsViewModel());
        }

        var cartCount = await context.CartItems
            .Where(item => item.Cart.UserId == userId)
            .SumAsync(item => (int?)item.Quantity) ?? 0;

        var wishlistCount = await context.WishlistItems
            .CountAsync(item => item.UserId == userId);

        var notificationCount = await context.Notifications
            .CountAsync(notification =>
                notification.UserId == userId &&
                !notification.IsRead);

        return View(new NavbarCountsViewModel
        {
            CartCount = cartCount,
            WishlistCount = wishlistCount,
            NotificationCount = notificationCount
        });
    }
}

public class NavbarCountsViewModel
{
    public int CartCount { get; set; }

    public int WishlistCount { get; set; }

    public int NotificationCount { get; set; }
}