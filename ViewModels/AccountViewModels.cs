using System.ComponentModel.DataAnnotations;
using AyoraStyleHub.Models;

namespace AyoraStyleHub.ViewModels;

public class ProfileViewModel
{
    public ApplicationUser User { get; set; } = null!;

    public CustomerProfile? Profile { get; set; }

    public List<Address> Addresses { get; set; } = [];

    public int OrderCount { get; set; }

    public int WishlistCount { get; set; }

    public int NotificationCount { get; set; }
}

public class EditProfileViewModel
{
    [Required]
    [StringLength(100)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Phone]
    [StringLength(30)]
    [Display(Name = "Phone Number")]
    public string? PhoneNumber { get; set; }

    [Phone]
    [StringLength(30)]
    [Display(Name = "Alternate Phone")]
    public string? AlternatePhone { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Date of Birth")]
    public DateTime? DateOfBirth { get; set; }

    [StringLength(30)]
    public string? Gender { get; set; }

    [StringLength(50)]
    [Display(Name = "Preferred Clothing Size")]
    public string? PreferredClothingSize { get; set; }

    [StringLength(50)]
    [Display(Name = "Preferred Shoe Size")]
    public string? PreferredShoeSize { get; set; }

    [StringLength(100)]
    [Display(Name = "Style Preference")]
    public string? StylePreference { get; set; }

    [StringLength(200)]
    [Display(Name = "Favorite Colors")]
    public string? FavoriteColors { get; set; }

    [Display(Name = "Sale Alerts")]
    public bool WantsSaleAlerts { get; set; }

    [Display(Name = "New Arrival Alerts")]
    public bool WantsNewArrivalAlerts { get; set; }

    public string? CurrentProfileImageUrl { get; set; }

    [Display(Name = "Profile Picture")]
    public IFormFile? ProfileImage { get; set; }
}

public class AddressFormViewModel
{
    public int? Id { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [Phone]
    [StringLength(30)]
    public string Phone { get; set; } = string.Empty;

    [Required]
    [StringLength(250)]
    [Display(Name = "Address Line 1")]
    public string AddressLine1 { get; set; } = string.Empty;

    [StringLength(250)]
    [Display(Name = "Address Line 2")]
    public string? AddressLine2 { get; set; }

    [StringLength(100)]
    public string? Area { get; set; }

    [StringLength(150)]
    public string? Landmark { get; set; }

    [Required]
    [StringLength(100)]
    public string City { get; set; } = "Burewala";

    [Required]
    [StringLength(100)]
    public string Province { get; set; } = "Punjab";

    [StringLength(20)]
    [Display(Name = "Postal Code")]
    public string? PostalCode { get; set; }

    [StringLength(1000)]
    [Display(Name = "Delivery Instructions")]
    public string? DeliveryInstructions { get; set; }

    [Display(Name = "Default Address")]
    public bool IsDefault { get; set; }
}

public class ChangePasswordViewModel
{
    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Current Password")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required]
    [StringLength(
        100,
        ErrorMessage =
            "The {0} must be at least {2} characters long.",
        MinimumLength = 8)]
    [DataType(DataType.Password)]
    [Display(Name = "New Password")]
    public string NewPassword { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Confirm New Password")]
    [Compare(
        nameof(NewPassword),
        ErrorMessage =
            "The new password and confirmation password do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}