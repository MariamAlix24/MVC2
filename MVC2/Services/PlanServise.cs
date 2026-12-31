using MVC2.Repositories.Interfaces;
using MVC2.ViewModels.Plans;

namespace MVC2.Services
{
    public class PlanServise : IPlanService
    {
        private readonly IPlanRepository _planRepo;
        public PlanServise(IPlanRepository planRepo)//constructor injection//ClR create object of planRepo and pass it to the controller
        {
            _planRepo = planRepo;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepo.GetAllPlansAsync(ct: ct);
            var planViewModels = plans.Select(plan => new PlanViewModel
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
                IsActive = plan.IsActive
            });
            return planViewModels;
        }
        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetPlanByIdAsync(id, ct);
            if (plan == null)
            {
                return null;
            }
            var planVM = new UpdatePlanViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
            return planVM;
        }

        public async Task<bool> UpdateAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetPlanByIdAsync(id, ct);
            if (plan == null)
            {
                return false;
            }
            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;
            plan.Description = model.Description;
            plan.UpdatedAt = DateTime.Now;
            var result = await _planRepo.UpdateAsync(ct);
            return result > 0;
        }
    }
}
