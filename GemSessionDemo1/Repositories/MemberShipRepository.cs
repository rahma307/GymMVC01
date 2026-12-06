using GymSessionDemo1.Context;
using GymSessionDemo1.Entities;
using GymSessionDemo1.IRepositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSessionDemo1.Repositories
{
    public class MemberShipRepository/*(GymDbContext dbContext) */: ImembershipRepository // primary constructor
    {
        private readonly GymDbContext _dbContext;

        public MemberShipRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct)
        {
            return await _dbContext.Memberships.AnyAsync(predicate, ct);
        }
    }
}
