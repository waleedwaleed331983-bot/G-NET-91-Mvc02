using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface IMemberRepository: IGenericRepo<Member>
    {

        Task<Member?> GetMemberWithActiveOrUpcomingMemberShipById(int memberId, CancellationToken ct = default);

    }
}
