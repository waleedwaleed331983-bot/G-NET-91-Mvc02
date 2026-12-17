using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plans>> GetAllPlansAsync(CancellationToken ct = default);
    }
}
