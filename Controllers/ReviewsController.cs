using System.Security.Claims;
using AyoraStyleHub.Data;
using AyoraStyleHub.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AyoraStyleHub.Controllers;

[Authorize]
public class ReviewsController(
    ApplicationDbContext context) : Controller
{
    private string UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        int productId,
        int rating,
        int qualityRating,
        FitFeedback fitFeedback,
        string? sizePurchased,
        string title,
        string comment,
        bool wouldRecommend)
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

        rating = Math.Clamp(rating, 1, 5);
        qualityRating = Math.Clamp(qualityRating, 1, 5);

        if (string.IsNullOrWhiteSpace(title) ||
            string.IsNullOrWhiteSpace(comment))
        {
            TempData["Error"] =
                "Review title and comment are required.";
            return RedirectToAction(
                "Details",
                "Shop",
                new { id = productId });
        }

        var hasDeliveredOrder = await context.OrderItems
            .AnyAsync(item =>
                item.ProductId == productId &&
                item.Order.UserId == UserId &&
                item.Order.Status == OrderStatus.Delivered);

        if (!hasDeliveredOrder)
        {
            TempData["Error"] =
                "You can review this product after delivery.";
            return RedirectToAction(
                "Details",
                "Shop",
                new { id = productId });
        }

        var alreadyReviewed = await context.Reviews
            .AnyAsync(review =>
                review.ProductId == productId &&
                review.UserId == UserId);

        if (alreadyReviewed)
        {
            TempData["Error"] =
                "You have already reviewed this product.";
            return RedirectToAction(
                "Details",
                "Shop",
                new { id = productId });
        }

        var review = new Review
        {
            ProductId = productId,
            UserId = UserId,
            Rating = rating,
            QualityRating = qualityRating,
            FitFeedback = fitFeedback,
            SizePurchased =
                string.IsNullOrWhiteSpace(sizePurchased)
                    ? null
                    : sizePurchased.Trim(),
            Title = title.Trim(),
            Comment = comment.Trim(),
            WouldRecommend = wouldRecommend,
            IsApproved = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.Reviews.Add(review);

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
                    Type = NotificationType.General,
                    Title = "New review awaiting approval",
                    Message =
                        $"A customer reviewed {product.Name}.",
                    LinkUrl = "/Admin/Reviews"
                });
            }
        }

        await context.SaveChangesAsync();

        TempData["Success"] =
            "Thank you. Your review was submitted for admin approval.";

        return RedirectToAction(
            "Details",
            "Shop",
            new { id = productId });
    }
}