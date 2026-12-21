using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels;

// Only the fields that are allowed to change. Name is shown read-only.
public class UpdateMemberViewModel
{
    public string Name { get; set; } = default!;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [StringLength(100, MinimumLength = 5, ErrorMessage = "Email must be 5 - 100 characters")]
    public string Email { get; set; } = default!;

    [Required(ErrorMessage = "Phone is required")]
    [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone must be a valid Egyptian number (11 digits)")]
    public string Phone { get; set; } = default!;

    [Display(Name = "Building number")]
    [Required(ErrorMessage = "Building number is required")]
    [Range(1, 9000, ErrorMessage = "Building number must be between 1 and 9000")]
    public int? BuildingNumber { get; set; }

    [Required(ErrorMessage = "Street is required")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "Street must be 2 - 30 characters")]
    [RegularExpression(@"^[\p{L}0-9 ]+$", ErrorMessage = "Letters, numbers and spaces only")]
    public string Street { get; set; } = default!;

    [Required(ErrorMessage = "City is required")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "City must be 2 - 30 characters")]
    [RegularExpression(@"^[\p{L}0-9 ]+$", ErrorMessage = "Letters, numbers and spaces only")]
    public string City { get; set; } = default!;
}
