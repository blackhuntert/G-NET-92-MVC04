using GymManagementSystem.ViewModels;

namespace GymManagementSystem.Services.Interfaces;

public interface IMemberService
{
    Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);

    // null = member not found
    Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);
}
