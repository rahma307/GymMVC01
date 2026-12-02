using GymSessionDemo1.Context;
using GymSessionDemo1.IRepositories;
using GymSessionDemo1.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymSessionDemo1.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepositories _planrepo;

        // this isn't correct solution 
        //private GymDbContext dbcontext = new GymDbContext(); // resolved bu DI

        //private PlanRepositories  planRepo= new PlanRepositories(); // لسه برضو هنا محلناش مشكله d هو كده بيعتمد دايركت علي concrete class 

        //search in database about all plans so this is heavy operation async so it will return task

        //private IPlanRepositories planRepo = new PlanRepositories();
        //private IPlanRepositories planRepo = new FakePlanRepositories();
        // هنا مشكله كمان وهي ان انا اللي بكريت obj فالحل ان نعمل dependacy injection
        //private IPlanRepositories planRepo = new PlanRepositories();  


        public PlanController(IPlanRepositories planrepo)
        {
           _planrepo = planrepo;
        }

       

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            //var plans = await   dbcontext.Plans.ToListAsync();  // get all product from database and save it locally
            var plans =await _planrepo.GetAllAsync(ct); 
            return View(plans); // stronglytyped data
        }
        public IActionResult IndexTest()
        {
            return View();
        }
    }
}
