using Microsoft.AspNetCore.Mvc;
using MVC2.Repositories.Interfaces;
namespace MVC2.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepo;
        public PlanController(IPlanRepository planRepo)//constructor injection//ClR create object of planRepo and pass it to the controller
        {
            _planRepo = planRepo;
        }
        //url : https://localhost:44393/Plan/Index
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRepo.GetAllPlansAsync(ct: ct);
            return View(plans);
        }
        //Get Action Based on the URL : https://localhost:44393/Plan/Edit/1
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Plan Id";
                return RedirectToAction(nameof(Index));
            }
            var plan = await _planRepo.GetPlanByIdAsync(id, ct);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Plan not found";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }
    }
}