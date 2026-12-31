using MVC2.ViewModels.Plans;

namespace MVC2.Services
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default);
    }
}
