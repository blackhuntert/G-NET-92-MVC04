using GymManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers;

public class MemberController : Controller
{
    private readonly IMemberService _memberService;

    public MemberController(IMemberService memberService) => _memberService = memberService;

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var members = await _memberService.GetAllMembersAsync(ct);
        return View(members);
    }

    
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var member = await _memberService.GetMemberDetailsAsync(id, ct);
        if (member is null)
        {
            TempData["ErrorMessage"] = "Member not found";
            return RedirectToAction(nameof(Index));
        }
        return View(member);
    }
}
