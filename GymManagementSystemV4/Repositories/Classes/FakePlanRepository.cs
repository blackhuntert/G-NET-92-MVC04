using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;

namespace GymManagementSystem.Repositories.Classes;

// Test data without a database: shows how an implementation can be swapped
public class FakePlanRepository : IPlanRepository
{
    private readonly List<Plan> _plans = new()
    {
        new() { Id = 1, Name = "Basic Monthly", Description = "Full gym floor access.", DurationDays = 30, Price = 700, IsActive = true },
        new() { Id = 2, Name = "Student Monthly", Description = "Off-peak access for students.", DurationDays = 30, Price = 450 }
    };

    public Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default) =>
        Task.FromResult<IEnumerable<Plan>>(_plans);

    public Task<Plan?> GetPlanbyIdAsync(int id, CancellationToken ct = default) =>
        Task.FromResult(_plans.FirstOrDefault(p => p.Id == id));

    public Task<int> UpdateAsync(Plan plan, CancellationToken ct = default) => Task.FromResult(1);
}
