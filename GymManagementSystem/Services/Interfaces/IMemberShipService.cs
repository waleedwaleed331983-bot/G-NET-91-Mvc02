using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.MemberShip;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipWithPlanAndMembers(CancellationToken ct = default);
        Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default);
        Task<bool> CreateMemberShipAsync(CreateMemberShipViewModel model, CancellationToken ct = default);
        Task<bool> CancelMemberShipAsync(int memnerId, CancellationToken ct = default);
    }
}
