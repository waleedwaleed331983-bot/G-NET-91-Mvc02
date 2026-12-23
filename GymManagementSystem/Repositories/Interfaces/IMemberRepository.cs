using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);
        Task<Member?> GetMemberWithActiveOrUpcomingMemberShipById(int memberId, CancellationToken ct = default);
        Task<int> AddAsync(Member member, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Member, bool>> expression, CancellationToken ct = default);
        Task<Member?> firstOrDefault(Expression<Func<Member, bool>> expression, bool tracking = false, CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<bool> DeleteAsync(Member member, CancellationToken ct = default);
    }
}
