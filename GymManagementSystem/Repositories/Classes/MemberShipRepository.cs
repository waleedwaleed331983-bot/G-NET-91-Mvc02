using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class MemberShipRepository : GenericRepo<MemberShip> , IMemberShipRepository
    {


        public MemberShipRepository(MyContextClass myContextClass):base(myContextClass)
        {

        }

        public async Task<IEnumerable<MemberShip>> GetAllMemberShipWithPlanAndMembers(CancellationToken ct = default)
        {
            return await _myContextClass.MemberShips.Include(ms => ms.Member)
                .Include(ms => ms.Plan)
                .OrderBy(ms => ms.StartDate)
                .ToListAsync();
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _myContextClass.MemberShips.Where(m => m.MemberId == memberId && m.EndDate > now).MaxAsync(m => (DateTime?)m.EndDate);
        }
    }
}
