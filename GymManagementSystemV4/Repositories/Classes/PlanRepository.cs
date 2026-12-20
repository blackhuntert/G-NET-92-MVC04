using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes;

public class PlanRepository : IPlanRepository
{
    private readonly GymDbContext _dbContext;

    public PlanRepository(GymDbContext dbContext) => _dbContext = dbContext;

    public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default) =>
        await _dbContext.Plans.AsNoTracking().ToListAsync(ct);

    public async Task<Plan?> GetPlanbyIdAsync(int id, CancellationToken ct = default) =>
        await _dbContext.Plans.FindAsync(new object[] { id }, ct);

    // Returns the number of affected rows (0 = nothing saved)
    public async Task<int> UpdateAsync(Plan plan, CancellationToken ct = default)
    {
        _dbContext.Plans.Update(plan);
        return await _dbContext.SaveChangesAsync(ct);
    }
}
