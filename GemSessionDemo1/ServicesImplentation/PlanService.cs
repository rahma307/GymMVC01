using GymSessionDemo1.IRepositories;
using GymSessionDemo1.ServicesContract;
using GymSessionDemo1.ViewModels.PlanViewModels;

namespace GymSessionDemo1.ServicesImplentation
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepositories _planrepo;
        private readonly ImembershipRepository _memberRepo;

        public PlanService(IPlanRepositories planrepo, ImembershipRepository MemberRepo)
        {
            _planrepo = planrepo;
            _memberRepo = MemberRepo;
        }
        public async Task<IEnumerable<PlanViewModels>> GetAllPlansAsync(CancellationToken ct = default)
        {
            //var plans = await   dbcontext.Plans.ToListAsync();  // get all product from database and save it locally
            var plans = await _planrepo.GetAllAsync(ct);
            var PlansViewModels = plans.Select(p => new PlanViewModels()
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Description = p.Description,
                IsActive = p.IsActive,
                DurationDays = p.DurationDays
            }); // manual mapping 

            return PlansViewModels;
        }

        public  async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planrepo.GetByIdAsync(id, ct);
            if (plan is null || plan.IsActive == false)
            {
                return null;
            }
            // retreive memberships has planid , check enddatw>time.now
            //var hasActiveMemberShips = await _memberRepo.AnyAsync(m => m.PlanId == id && m.EndtDate > DateTime.Now, ct);
            var hasActiveMemberShips = await HasCurrentActiveMemberShipAsync(id, ct);

            if (hasActiveMemberShips)
            {
                return null;

            }
            //return View(plan); // old way 

            var UpdatedPlan = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                DurationDays = plan.DurationDays
            };

            return UpdatedPlan;
        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planrepo.GetByIdAsync(id, ct);
            if (plan is null || (plan.IsActive && await HasCurrentActiveMemberShipAsync(id, ct)))
                return false;
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            var result = await _planrepo.UpdateAsync(ct) > 0;
            return result;

         }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatePlan, CancellationToken ct = default)
        {

            var plan = await _planrepo.GetByIdAsync(id, ct);
            if (plan is null || plan.IsActive == false)
            {
                return false;
            }
            // retreive memberships has planid , check enddatw>time.now
            //var hasActiveMemberShips = await _memberRepo.AnyAsync(m => m.PlanId == id && m.EndtDate > DateTime.Now, ct);
            var hasActiveMemberShips =  await HasCurrentActiveMemberShipAsync(id, ct);
            if (hasActiveMemberShips)
            {
                return false;
            }

            plan.Price = updatePlan.Price;
            plan.Description = updatePlan.Description;
            plan.DurationDays = updatePlan.DurationDays;

            plan.UpdatedAt = DateTime.Now;

            var result = await _planrepo.UpdateAsync(ct) > 0;
            return result;

        }


        private  async Task<bool>  HasCurrentActiveMemberShipAsync(int id , CancellationToken ct)
        {
            var hasActiveMemberShips = await _memberRepo.AnyAsync(m => m.PlanId == id && m.EndtDate > DateTime.Now, ct);
            return hasActiveMemberShips;
        }
   
    
    }
}
