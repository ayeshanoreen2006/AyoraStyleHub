#nullable disable

using System.ComponentModel.DataAnnotations;
using AyoraStyleHub.Data;
using AyoraStyleHub.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AyoraStyleHub.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class RegisterModel(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    ApplicationDbContext context) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; }

    public string ReturnUrl { get; set; }

    public class InputModel
    {
        [Required]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required]
        [Phone]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }

        [StringLength(50)]
        [Display(Name = "Preferred Clothing Size")]
        public string PreferredClothingSize { get; set; }

        [StringLength(50)]
        [Display(Name = "Preferred Shoe Size")]
        public string PreferredShoeSize { get; set; }

        [StringLength(100)]
        [Display(Name = "Style Preference")]
        public string StylePreference { get; set; }

        [Required]
        [StringLength(
            100,
            ErrorMessage =
                "The {0} must be at least {2} characters long.",
            MinimumLength = 8)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare(
            nameof(Password),
            ErrorMessage =
                "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
    }

    public void OnGet(string returnUrl = null)
    {
        ReturnUrl = returnUrl ?? Url.Content("~/");
    }

    public async Task<IActionResult> OnPostAsync(
        string returnUrl = null)
    {
        ReturnUrl = returnUrl ?? Url.Content("~/");

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = new ApplicationUser
        {
            UserName = Input.Email,
            Email = Input.Email,
            FullName = Input.FullName.Trim(),
            PhoneNumber = Input.PhoneNumber.Trim(),
            EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await userManager.CreateAsync(
            user,
            Input.Password);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(
                    string.Empty,
                    error.Description);
            }

            return Page();
        }

        await userManager.AddToRoleAsync(user, "Customer");

        context.CustomerProfiles.Add(new CustomerProfile
        {
            UserId = user.Id,
            PreferredClothingSize =
                string.IsNullOrWhiteSpace(
                    Input.PreferredClothingSize)
                    ? null
                    : Input.PreferredClothingSize,
            PreferredShoeSize =
                string.IsNullOrWhiteSpace(
                    Input.PreferredShoeSize)
                    ? null
                    : Input.PreferredShoeSize,
            StylePreference =
                string.IsNullOrWhiteSpace(
                    Input.StylePreference)
                    ? "Elegant"
                    : Input.StylePreference,
            WantsSaleAlerts = true,
            WantsNewArrivalAlerts = true
        });

        await context.SaveChangesAsync();

        await signInManager.SignInAsync(
            user,
            isPersistent: false);

        TempData["Success"] =
            "Welcome to AyoraStyleHub. Your account has been created.";

        return LocalRedirect(ReturnUrl);
    }
}