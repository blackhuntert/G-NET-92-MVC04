namespace GymManagementSystem.ViewModels;

// Used by Member/Details: everything in MemberViewModel + the extra fields
public class MemberDetailsViewModel : MemberViewModel
{
    public string DateOfBirth { get; set; } = default!;
    public string Address { get; set; } = default!;
    public string? MembershipStatus { get; set; }   // Active / Upcoming
    public string? PlanName { get; set; }
    public string? MembershipStartDate { get; set; }
    public string? MembershipEndDate { get; set; }
}
