using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Reposatories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Reposatories.Classes
{
    public class MembershipRepository : IMembershipRepository
        
    {
        private readonly GymDbContext _dbContext;
        public MembershipRepository(GymDbContext dbContext) 
        {
            _dbContext = dbContext;
        }

        public GymDbContext DbContext { get; }

        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.MemberShips.AnyAsync(predicate , ct);
        }
    }
}
