using GymSessionDemo1.Entities;
using System.Linq.Expressions;

namespace GymSessionDemo1.IRepositories
{
    public interface ImembershipRepository
    {

        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct);
    }
}
