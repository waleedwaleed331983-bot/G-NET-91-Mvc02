using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.Plan;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllAsync(CancellationToken ct = default);
        Task<PlanUpdatedViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(int id, PlanUpdatedViewModel updatedPlan, CancellationToken ct = default);
        Task<bool> ToggleStatus(int id, CancellationToken ct = default);
    }
}
