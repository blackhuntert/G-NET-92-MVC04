using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels;

namespace GymManagementSystem.Services.Implementation;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepository;

    public MemberService(IMemberRepository memberRepository) => _memberRepository = memberRepository;

    public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
    {
        var members = await _memberRepository.GetAllAsync(ct);
        return members.Select(m => new MemberViewModel
        {
            Id = m.Id,
            Name = m.Name,
            Email = m.Email,
            Phone = m.Phone,
            Gender = m.Gender.ToString(),
            Photo = m.Photo
        });
    }

    public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
    {
        var member = await _memberRepository.GetByIdAsync(id, ct);
        if (member is null) return null;

        // Prefer the membership running now, otherwise the next upcoming one
        var now = DateTime.Now;
        var membership = member.MemberShips
                             .Where(ms => ms.StartDate <= now && ms.EndDate > now)
                             .OrderByDescending(ms => ms.EndDate)
                             .FirstOrDefault()
                         ?? member.MemberShips
                             .Where(ms => ms.StartDate > now)
                             .OrderBy(ms => ms.StartDate)
                             .FirstOrDefault();

        return new MemberDetailsViewModel
        {
            Id = member.Id,
            Name = member.Name,
            Email = member.Email,
            Phone = member.Phone,
            Gender = member.Gender.ToString(),
            Photo = member.Photo,
            DateOfBirth = member.DateOfBirth.ToShortDateString(),
            Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}",
            MembershipStatus = membership is null ? null : (membership.StartDate <= now ? "Active" : "Upcoming"),
            PlanName = membership?.Plan.Name,
            MembershipStartDate = membership?.StartDate.ToShortDateString(),
            MembershipEndDate = membership?.EndDate.ToShortDateString()
        };
    }
}
