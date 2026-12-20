using System.Linq.Expressions;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes;

public class MembershipRepository : IMembershipRepository
{
    private readonly GymDbContext _dbContext;

    public MembershipRepository(GymDbContext dbContext) => _dbContext = dbContext;

    public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default) =>
        await _dbContext.MemberShips.AnyAsync(predicate, ct);
}
