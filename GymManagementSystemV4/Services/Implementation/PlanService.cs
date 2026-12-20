using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels;

namespace GymManagementSystem.Services.Implementation;

public class PlanService : IPlanService
{
    private readonly IPlanRepository _planRepository;
    private readonly IMembershipRepository _membershipRepository;

    public PlanService(IPlanRepository planRepository, IMembershipRepository membershipRepository)
    {
        _planRepository = planRepository;
        _membershipRepository = membershipRepository;
    }

    public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
    {
        var plans = await _planRepository.GetAllAsync(ct);
        return plans.Select(p => new PlanViewModel
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            DurationDays = p.DurationDays,
            Price = p.Price,
            IsActive = p.IsActive
        }).OrderBy(p => p.Price);
    }

    // null = plan not found, inactive, or locked by current memberships
    public async Task<UpdatePlanViewModel?> GetPlanToUpdate(int planId, CancellationToken ct = default)
    {
        var plan = await _planRepository.GetPlanbyIdAsync(planId, ct);
        if (plan is null || !plan.IsActive) return null;
        if (await HasCurrentMembershipsAsync(planId, ct)) return null;

        return new UpdatePlanViewModel
        {
            PlanName = plan.Name,
            Description = plan.Description,
            Price = plan.Price,
            DurationDays = plan.DurationDays
        };
    }

    public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default)
    {
        var plan = await _planRepository.GetPlanbyIdAsync(id, ct);
        if (plan is null || !plan.IsActive) return false;
        if (await HasCurrentMembershipsAsync(id, ct)) return false;

        plan.Description = model.Description;
        plan.Price = model.Price;
        plan.DurationDays = model.DurationDays;
        plan.UpdatedAt = DateTime.Now;
        return await _planRepository.UpdateAsync(plan, ct) > 0;
    }

    public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
    {
        var plan = await _planRepository.GetPlanbyIdAsync(id, ct);
        if (plan is null) return false;

        // Only an active plan can be locked; activating an inactive one is always allowed
        if (plan.IsActive && await HasCurrentMembershipsAsync(id, ct)) return false;

        plan.IsActive = !plan.IsActive;
        plan.UpdatedAt = DateTime.Now;
        return await _planRepository.UpdateAsync(plan, ct) > 0;
    }

    private Task<bool> HasCurrentMembershipsAsync(int planId, CancellationToken ct) =>
        _membershipRepository.AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct);
}
