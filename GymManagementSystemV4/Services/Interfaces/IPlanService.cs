using GymManagementSystem.ViewModels;

namespace GymManagementSystem.Services.Interfaces;

public interface IPlanService
{
    Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
    Task<UpdatePlanViewModel?> GetPlanToUpdate(int planId, CancellationToken ct = default);
    Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default);
    Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default);
}
