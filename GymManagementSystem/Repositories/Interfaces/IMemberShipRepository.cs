using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface IMemberShipRepository: IGenericRepo<MemberShip>
    {
        Task<IEnumerable<MemberShip>> GetAllMemberShipWithPlanAndMembers(CancellationToken ct = default);
    }
}
