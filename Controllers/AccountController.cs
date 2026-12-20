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
public class AccountController(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IWebHostEnvironment environment) : Controller
{
    private string UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Profile()
    {
        var user = await userManager.FindByIdAsync(UserId);

        if (user is null)
        {
            return NotFound();
        }

        var profile = await context.CustomerProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(item =>
                item.UserId == UserId);

        var addresses = await context.Addresses
            .AsNoTracking()
            .Where(address => address.UserId == UserId)
            .OrderByDescending(address => address.IsDefault)
            .ThenByDescending(address => address.CreatedAt)
            .ToListAsync();

        return View(new ProfileViewModel
        {
            User = user,
            Profile = profile,
            Addresses = addresses,
            OrderCount = await context.Orders
                .CountAsync(order =>
                    order.UserId == UserId),
            WishlistCount = await context.WishlistItems
                .CountAsync(item =>
                    item.UserId == UserId),
            NotificationCount = await context.Notifications
                .CountAsync(notification =>
                    notification.UserId == UserId &&
                    !notification.IsRead)
        });
    }

    public async Task<IActionResult> EditProfile()
    {
        var user = await userManager.FindByIdAsync(UserId);

        if (user is null)
        {
            return NotFound();
        }

        var profile = await GetOrCreateProfileAsync();

        return View(new EditProfileViewModel
        {
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            PhoneNumber = user.PhoneNumber,
            AlternatePhone = profile.AlternatePhone,
            DateOfBirth = profile.DateOfBirth,
            Gender = profile.Gender,
            PreferredClothingSize =
                profile.PreferredClothingSize,
            PreferredShoeSize =
                profile.PreferredShoeSize,
            StylePreference = profile.StylePreference,
            FavoriteColors = profile.FavoriteColors,
            WantsSaleAlerts = profile.WantsSaleAlerts,
            WantsNewArrivalAlerts =
                profile.WantsNewArrivalAlerts,
            CurrentProfileImageUrl =
                profile.ProfileImageUrl
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProfile(
        EditProfileViewModel model)
    {
        var user = await userManager.FindByIdAsync(UserId);

        if (user is null)
        {
            return NotFound();
        }

        var profile = await GetOrCreateProfileAsync();
        model.CurrentProfileImageUrl =
            profile.ProfileImageUrl;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var emailOwner = await userManager
            .FindByEmailAsync(model.Email);

        if (emailOwner is not null &&
            emailOwner.Id != UserId)
        {
            ModelState.AddModelError(
                nameof(model.Email),
                "This email is already used by another account.");
            return View(model);
        }

        if (model.ProfileImage is not null)
        {
            var imageUrl = await SaveProfileImageAsync(
                model.ProfileImage);

            if (imageUrl is null)
            {
                ModelState.AddModelError(
                    nameof(model.ProfileImage),
                    "Upload a JPG, JPEG, PNG, or WEBP image up to 5 MB.");
                return View(model);
            }

            profile.ProfileImageUrl = imageUrl;
        }

        user.FullName = model.FullName.Trim();
        user.Email = model.Email.Trim();
        user.UserName = model.Email.Trim();
        user.PhoneNumber =
            string.IsNullOrWhiteSpace(model.PhoneNumber)
                ? null
                : model.PhoneNumber.Trim();

        var updateResult =
            await userManager.UpdateAsync(user);

        if (!updateResult.Succeeded)
        {
            foreach (var error in updateResult.Errors)
            {
                ModelState.AddModelError(
                    string.Empty,
                    error.Description);
            }

            return View(model);
        }

        profile.AlternatePhone = model.AlternatePhone;
        profile.DateOfBirth = model.DateOfBirth;
        profile.Gender = model.Gender;
        profile.PreferredClothingSize =
            model.PreferredClothingSize;
        profile.PreferredShoeSize =
            model.PreferredShoeSize;
        profile.StylePreference =
            model.StylePreference;
        profile.FavoriteColors =
            model.FavoriteColors;
        profile.WantsSaleAlerts =
            model.WantsSaleAlerts;
        profile.WantsNewArrivalAlerts =
            model.WantsNewArrivalAlerts;
        profile.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();
        await signInManager.RefreshSignInAsync(user);

        TempData["Success"] =
            "Profile updated successfully.";

        return RedirectToAction(nameof(Profile));
    }

    public IActionResult AddAddress()
    {
        return View("AddressForm", new AddressFormViewModel());
    }

    public async Task<IActionResult> EditAddress(int id)
    {
        var address = await context.Addresses
            .AsNoTracking()
            .FirstOrDefaultAsync(item =>
                item.Id == id &&
                item.UserId == UserId);

        if (address is null)
        {
            return NotFound();
        }

        return View("AddressForm", new AddressFormViewModel
        {
            Id = address.Id,
            FullName = address.FullName,
            Phone = address.Phone,
            AddressLine1 = address.AddressLine1,
            AddressLine2 = address.AddressLine2,
            Area = address.Area,
            Landmark = address.Landmark,
            City = address.City,
            Province = address.Province,
            PostalCode = address.PostalCode,
            DeliveryInstructions =
                address.DeliveryInstructions,
            IsDefault = address.IsDefault
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveAddress(
        AddressFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("AddressForm", model);
        }

        Address address;

        if (model.Id.HasValue)
        {
            var existingAddress = await context.Addresses
                .FirstOrDefaultAsync(item =>
                    item.Id == model.Id.Value &&
                    item.UserId == UserId);

            if (existingAddress is null)
            {
                return NotFound();
            }

            address = existingAddress;
        }
        else
        {
            address = new Address
            {
                UserId = UserId
            };
            context.Addresses.Add(address);
        }

        address.FullName = model.FullName.Trim();
        address.Phone = model.Phone.Trim();
        address.AddressLine1 =
            model.AddressLine1.Trim();
        address.AddressLine2 =
            string.IsNullOrWhiteSpace(model.AddressLine2)
                ? null
                : model.AddressLine2.Trim();
        address.Area = model.Area;
        address.Landmark = model.Landmark;
        address.City = model.City.Trim();
        address.Province = model.Province.Trim();
        address.PostalCode = model.PostalCode;
        address.Country = "Pakistan";
        address.DeliveryInstructions =
            model.DeliveryInstructions;

        var hasOtherAddress = await context.Addresses
            .AnyAsync(item =>
                item.UserId == UserId &&
                item.Id != address.Id);

        address.IsDefault =
            model.IsDefault || !hasOtherAddress;

        if (address.IsDefault)
        {
            var otherAddresses = await context.Addresses
                .Where(item =>
                    item.UserId == UserId &&
                    item.Id != address.Id)
                .ToListAsync();

            foreach (var otherAddress in otherAddresses)
            {
                otherAddress.IsDefault = false;
            }
        }

        await context.SaveChangesAsync();

        TempData["Success"] =
            "Delivery address saved successfully.";

        return RedirectToAction(nameof(Profile));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetDefaultAddress(
        int id)
    {
        var addresses = await context.Addresses
            .Where(address => address.UserId == UserId)
            .ToListAsync();

        var selected = addresses.FirstOrDefault(
            address => address.Id == id);

        if (selected is null)
        {
            return NotFound();
        }

        foreach (var address in addresses)
        {
            address.IsDefault = address.Id == id;
        }

        await context.SaveChangesAsync();

        TempData["Success"] =
            "Default delivery address updated.";

        return RedirectToAction(nameof(Profile));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAddress(int id)
    {
        var address = await context.Addresses
            .FirstOrDefaultAsync(item =>
                item.Id == id &&
                item.UserId == UserId);

        if (address is null)
        {
            return NotFound();
        }

        var wasDefault = address.IsDefault;
        context.Addresses.Remove(address);
        await context.SaveChangesAsync();

        if (wasDefault)
        {
            var nextAddress = await context.Addresses
                .Where(item => item.UserId == UserId)
                .OrderByDescending(item => item.CreatedAt)
                .FirstOrDefaultAsync();

            if (nextAddress is not null)
            {
                nextAddress.IsDefault = true;
                await context.SaveChangesAsync();
            }
        }

        TempData["Success"] =
            "Delivery address deleted.";

        return RedirectToAction(nameof(Profile));
    }

    public IActionResult ChangePassword()
    {
        return View(new ChangePasswordViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(
        ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await userManager.FindByIdAsync(UserId);

        if (user is null)
        {
            return NotFound();
        }

        var result = await userManager.ChangePasswordAsync(
            user,
            model.CurrentPassword,
            model.NewPassword);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(
                    string.Empty,
                    error.Description);
            }

            return View(model);
        }

        await signInManager.RefreshSignInAsync(user);

        TempData["Success"] =
            "Password changed successfully.";

        return RedirectToAction(nameof(Profile));
    }

    private async Task<CustomerProfile>
        GetOrCreateProfileAsync()
    {
        var profile = await context.CustomerProfiles
            .FirstOrDefaultAsync(item =>
                item.UserId == UserId);

        if (profile is not null)
        {
            return profile;
        }

        profile = new CustomerProfile
        {
            UserId = UserId,
            StylePreference = "Elegant",
            WantsSaleAlerts = true,
            WantsNewArrivalAlerts = true
        };

        context.CustomerProfiles.Add(profile);
        await context.SaveChangesAsync();
        return profile;
    }

    private async Task<string?> SaveProfileImageAsync(
        IFormFile image)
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
            "profiles");

        Directory.CreateDirectory(folder);

        var fileName =
            $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(folder, fileName);

        await using var stream =
            new FileStream(filePath, FileMode.Create);
        await image.CopyToAsync(stream);

        return $"/images/profiles/{fileName}";
    }
}