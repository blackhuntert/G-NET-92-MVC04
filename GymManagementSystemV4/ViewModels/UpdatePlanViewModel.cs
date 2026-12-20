using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels;

public class UpdatePlanViewModel
{
    // Shown read-only: the plan name can't be changed
    [Display(Name = "Name")]
    public string PlanName { get; set; } = default!;

    [Required(ErrorMessage = "Description is required")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "Description must be 5 - 200 characters")]
    public string Description { get; set; } = default!;

    [Required(ErrorMessage = "Price is required")]
    [Range(1, 100000, ErrorMessage = "Price must be between 1 and 100000")]
    public decimal Price { get; set; }

    [Display(Name = "Duration (days)")]
    [Required(ErrorMessage = "Duration is required")]
    [Range(1, 365, ErrorMessage = "Duration must be 1 - 365 days")]
    public int DurationDays { get; set; }
}
