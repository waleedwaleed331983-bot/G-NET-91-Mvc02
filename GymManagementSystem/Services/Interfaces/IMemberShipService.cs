using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.MemberShip;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipWithPlanAndMembers(CancellationToken ct = default);
    }
}
