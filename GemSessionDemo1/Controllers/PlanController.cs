using GymSessionDemo1.Context;
using GymSessionDemo1.Entities;
using GymSessionDemo1.IRepositories;
using GymSessionDemo1.Repositories;
using GymSessionDemo1.ServicesContract;
using GymSessionDemo1.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymSessionDemo1.Controllers
{
    public class PlanController : Controller
    {
        //private readonly IPlanRepositories _planrepo;

        //public readonly ImembershipRepository _MemberRepo;
        private readonly IPlanService planservice;

        // this isn't correct solution 
        //private GymDbContext dbcontext = new GymDbContext(); // resolved bu DI

        //private PlanRepositories  planRepo= new PlanRepositories(); // لسه برضو هنا محلناش مشكله d هو كده بيعتمد دايركت علي concrete class 

        //search in database about all plans so this is heavy operation async so it will return task

        //private IPlanRepositories planRepo = new PlanRepositories();
        //private IPlanRepositories planRepo = new FakePlanRepositories();
        // هنا مشكله كمان وهي ان انا اللي بكريت obj فالحل ان نعمل dependacy injection
        //private IPlanRepositories planRepo = new PlanRepositories();  


        //public PlanController(IPlanRepositories planrepo,ImembershipRepository MemberRepo)
        //{
        //   _planrepo = planrepo;
        //    _MemberRepo = MemberRepo;
        //}


        // old way without viewmodel

        //public async Task<IActionResult> Index(CancellationToken ct)
        //{
        //    //var plans = await   dbcontext.Plans.ToListAsync();  // get all product from database and save it locally
        //    var plans =await _planrepo.GetAllAsync(ct); 
        //    return View(plans); // stronglytyped data
        //}

        public PlanController(IPlanService planservice)
        {
            this.planservice = planservice;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            #region Old
            ////var plans = await   dbcontext.Plans.ToListAsync();  // get all product from database and save it locally
            //var plans = await _planrepo.GetAllAsync(ct);
            //var PlansViewModels = plans.Select(p => new PlanViewModels()
            //{
            //    Id = p.Id,
            //    Name = p.Name,
            //    Price = p.Price,
            //    Description = p.Description,
            //    IsActive=p.IsActive,
            //    DurationDays=p.DurationDays
            //}); // manual mapping  
            #endregion

            var PlansViewModels = await planservice.GetAllPlansAsync(ct);

            return View(PlansViewModels); // stronglytyped data
        }

        public IActionResult IndexTest()
        {
            return View();
        }


        #region Viewdata vs viewBag
        // send data between controller and view 
        // use same storage 
        // both avaliable in same http request [no redirection will not survive]


        #endregion

        #region TempData
        // transfer extra information from controller to view 
        // but if there is a redirection tempdata will live with its value
        //stored in cookie / session 

        // send success message / error message

        // tempdata[key]= value
        // redirect to another request
        #endregion

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {

            #region OldImplementation
            // plan is null => no edit
            // plan is inactive => no edit
            // plan has active memberships => no edit
            //var plan = await _planrepo.GetByIdAsync(id, ct);
            //if (plan is  null || plan.IsActive==false)
            //{
            //    TempData["ErrorMessage"] = "this plan can't be updated because either not active or not found";
            //    return RedirectToAction(nameof(Index));
            //}
            //// retreive memberships has planid , check enddatw>time.now
            //var hasActiveMemberShips = await _MemberRepo.AnyAsync(m => m.PlanId == id && m.EndtDate > DateTime.Now, ct);
            //if (hasActiveMemberShips)
            //{
            //    TempData["ErrorMessage"] = "this plan can't be edited because it has active memberships ";
            //    return RedirectToAction(nameof(Index));
            //}
            ////return View(plan); // old way 

            //var UpdatedPlan = new UpdatePlanViewModel()
            //{
            //    PlanName = plan.Name,
            //    Price = plan.Price,
            //    Description = plan.Description,
            //    DurationDays = plan.DurationDays
            //}; 
            #endregion

            var UpdatedPlan =await planservice.GetPlanToUpdateAsync(id, ct);
           if(UpdatedPlan is null)
            {
                TempData["ErrorMessage"] = "This Plan can't be updated";
                return RedirectToAction(nameof(Index));
            }
            return View(UpdatedPlan);
        }


        // [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel updatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedPlan);
            }
            #region OldImplementation
            // عملنا الحاجات دي تاني علشان ممكن المستخدم يبعت داتا مش من الفورم اللي مفتوحه لا يتحايل عليا فلازم اتاكد تاني
            // plan is null => no edit
            // plan is inactive => no edit
            // plan has active memberships => no edit

            //var plan = await _planrepo.GetByIdAsync(id, ct);
            //if (plan is null || plan.IsActive == false)
            //{
            //    TempData["ErrorMessage"] = "this plan can't be updated because either not active or not found";
            //    return RedirectToAction(nameof(Index));
            //}
            //// retreive memberships has planid , check enddatw>time.now
            //var hasActiveMemberShips = await _MemberRepo.AnyAsync(m => m.PlanId == id && m.EndtDate > DateTime.Now, ct);
            //if (hasActiveMemberShips)
            //{
            //    TempData["ErrorMessage"] = "this plan can't be edited because it has active memberships ";
            //    return RedirectToAction(nameof(Index));
            //}

            //plan.Price = updatedPlan.Price;
            //plan.Description = updatedPlan.Description;
            //plan.DurationDays = updatedPlan.DurationDays;

            //plan.UpdatedAt = DateTime.Now;

            //var result = await _planrepo.UpdateAsync(ct)>0; 
            #endregion

            var result = await planservice.UpdatePlanAsync(id, updatedPlan, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Plan updated succesfuly";
                return RedirectToAction(nameof(Index));
            }

            else
            {
                ModelState.AddModelError("", "Plan can't be updated succesfully");
                return View(updatedPlan);
            }

        }


        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id , CancellationToken ct)
        {
            var result = await planservice.ToggleActivationAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Activity Changed";
                
            }
            else
            {
                TempData["ErrorMessage"] = "Plan failed to change activity";
             }

            return RedirectToAction(nameof(Index));
        }


    }
}
