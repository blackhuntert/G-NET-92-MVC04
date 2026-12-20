using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers;

public class PlanController : Controller
{
    private readonly IPlanService _planService;

    public PlanController(IPlanService planService) => _planService = planService;

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var planViewModels = await _planService.GetAllPlansAsync(ct);
        return View(planViewModels);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var planViewModel = await _planService.GetPlanToUpdate(id, ct);
        if (planViewModel is null)
        {
            TempData["ErrorMessage"] = "This plan can't be edited";
            return RedirectToAction(nameof(Index));
        }
        return View(planViewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel updatedPlan, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(updatedPlan);

        var res = await _planService.UpdatePlanAsync(id, updatedPlan, ct);
        if (res)
        {
            TempData["SuccessMessage"] = "Plan updated successfully";
            return RedirectToAction(nameof(Index));
        }

        ModelState.AddModelError(string.Empty, "Plan failed to update");
        return View(updatedPlan);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
    {
        var res = await _planService.ToggleActivationAsync(id, ct);
        if (res) TempData["SuccessMessage"] = "Plan status updated";
        else TempData["ErrorMessage"] = "Failed to update the plan status";
        return RedirectToAction(nameof(Index));
    }
}
