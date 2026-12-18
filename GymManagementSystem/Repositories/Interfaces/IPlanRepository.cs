using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plans>> GetAllPlansAsync(CancellationToken ct = default);
        Task<Plans?> GetPlanByIdAsync(int id, CancellationToken ct = default);
        Task<int> UpdatePlanAsync(CancellationToken ct = default);
    }
}
