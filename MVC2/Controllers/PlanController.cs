using Microsoft.AspNetCore.Mvc;
using MVC2.Services;
using MVC2.ViewModels.Plans;
namespace MVC2.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;
        private object _planRepo;

        public PlanController(IPlanService planService)//constructor injection//ClR create object of planRepo and pass it to the controller
        {
            _planService = planService;
        }
        //url : https://localhost:44393/Plan/Index
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var planViewModels = await _planService.GetAllPlansAsync(ct);

            return View(planViewModels);
        }
        //Get Action Based on the URL : https://localhost:44393/Plan/Edit/1
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Plan Id";
                return RedirectToAction(nameof(Index));
            }
            var plan = await _planService.GetPlanToUpdateAsync(id, ct);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Plan not found";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
                // Process the valid plan data
            }

            var result = await _planService.UpdateAsync(id, model, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Plan not found";
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMessage"] = "Plan updated successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}