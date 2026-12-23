using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly MyContextClass _myContextClass;

        public MemberRepository(MyContextClass myContextClass)
        {
            _myContextClass = myContextClass;
        }

        

        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        {
            return await _myContextClass.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetMemberWithActiveOrUpcomingMemberShipById(int memberId, CancellationToken ct = default)
        {
            var member = await _myContextClass.Members
                .Include(m => m.MemberShips.Where(ms => ms.EndDate >= DateTime.Now).OrderBy(ms => ms.StartDate).Take(1))
                .ThenInclude(ms => ms.Plan)
                .FirstOrDefaultAsync(m => m.Id == memberId, ct);
            return member;
        }
        public async Task<int> AddAsync(Member member, CancellationToken ct = default)
        {
            _myContextClass.Add(member);
            try
            {
                var res = await _myContextClass.SaveChangesAsync(ct);
                return res;
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> expression, CancellationToken ct = default)
        {
            return await _myContextClass.Members.AnyAsync(expression, ct);
            
        }

        public async Task<Member?> firstOrDefault(Expression<Func<Member, bool>> expression, bool tracking = false, CancellationToken ct = default)
        {
            if (tracking)
            {
                return await _myContextClass.Members.FirstOrDefaultAsync(expression, ct);
            }
            else
            {
                return await _myContextClass.Members.AsNoTracking().FirstOrDefaultAsync(expression, ct);
            }
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }


        public async Task<bool> DeleteAsync(Member member, CancellationToken ct = default)
        {
            var isDeleted = _myContextClass.Members.Remove(member);
            return await SaveAsync(ct) > 0;
        }
        private async Task<int> SaveAsync(CancellationToken ct)
        {
            try
            {
                return await _myContextClass.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
