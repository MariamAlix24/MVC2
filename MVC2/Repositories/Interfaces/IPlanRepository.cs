namespace MVC2.Repositories.Interfaces
{
    using MVC2.Entities;
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync(bool tracking = false, CancellationToken ct = default);
        Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}
