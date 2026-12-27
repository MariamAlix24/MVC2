using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC2.Contexts;
namespace MVC2.Controllers
{
    public class PlanController : Controller
    {
        private readonly GymDbContext dbContext = new GymDbContext();
        //url : https://localhost:44393/Plan/Index
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await dbContext.Plans.AsNoTracking().ToListAsync(ct);
            return View(plans);
        }
    }
}
