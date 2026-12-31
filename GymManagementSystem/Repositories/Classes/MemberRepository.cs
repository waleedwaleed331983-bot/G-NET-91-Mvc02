using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class MemberRepository : GenericRepo<Member>, IMemberRepository
    {


        public MemberRepository(MyContextClass myContextClass):base(myContextClass)
        {

        }

        public async Task<Member?> GetMemberWithActiveOrUpcomingMemberShipById(int memberId, CancellationToken ct = default)
        {
            var member = await _myContextClass.Members
                .Include(m => m.MemberShips.Where(ms => ms.EndDate >= DateTime.Now).OrderBy(ms => ms.StartDate).Take(1))
                .ThenInclude(ms => ms.Plan)
                .FirstOrDefaultAsync(m => m.Id == memberId, ct);
            return member;
        }

    }
}
