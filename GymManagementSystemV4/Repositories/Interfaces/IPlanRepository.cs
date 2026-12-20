using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Interfaces;

public interface IPlanRepository
{
    Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
    Task<Plan?> GetPlanbyIdAsync(int id, CancellationToken ct = default);
    Task<int> UpdateAsync(Plan plan, CancellationToken ct = default);
}
