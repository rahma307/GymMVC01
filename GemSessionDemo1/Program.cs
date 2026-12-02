using GymSessionDemo1.Context;
using GymSessionDemo1.IRepositories;
using GymSessionDemo1.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GemSessionDemo1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // register needed services 
            // Add services to the container.
            builder.Services.AddControllersWithViews(); // let clr to inject object from any controller when any route  to this controller 
            builder.Services.AddScoped<IPlanRepositories, PlanRepositories>();
            builder.Services.AddDbContext<GymDbContext>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            // لازم اعلم clr ايه هي ال objects اللي احنا عاوزينها 

 

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
