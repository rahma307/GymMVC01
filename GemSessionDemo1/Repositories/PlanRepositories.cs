using GymSessionDemo1.Context;
using GymSessionDemo1.Entities;
using GymSessionDemo1.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace GymSessionDemo1.Repositories
{
    public class PlanRepositories:IPlanRepositories
    {
        private readonly GymDbContext dbcontext;

        // this isn't correct solution 
        //private GymDbContext dbcontext = new GymDbContext();

        public PlanRepositories(GymDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct=default)
        {
            var plans = await dbcontext.Plans.AsNoTracking().ToListAsync(ct);
            return plans;
        }

    }
}
