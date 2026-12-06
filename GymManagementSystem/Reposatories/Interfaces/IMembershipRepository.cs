using GymManagementSystem.Entities;
using System.Linq.Expressions;
using System.Xml.Serialization;

namespace GymManagementSystem.Reposatories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate , CancellationToken ct = default);
    }
}
