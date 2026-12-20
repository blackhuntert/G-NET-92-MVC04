using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes;

public class MemberRepository : IMemberRepository
{
    private readonly GymDbContext _dbContext;

    public MemberRepository(GymDbContext dbContext) => _dbContext = dbContext;

    public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default) =>
        await _dbContext.Members.AsNoTracking().OrderBy(m => m.Name).ToListAsync(ct);

    // Loads the memberships and their plans too, because the details page shows them
    public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _dbContext.Members
            .AsNoTracking()
            .Include(m => m.MemberShips).ThenInclude(ms => ms.Plan)
            .FirstOrDefaultAsync(m => m.Id == id, ct);
}
