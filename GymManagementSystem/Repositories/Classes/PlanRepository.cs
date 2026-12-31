using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly MyContextClass _context;
        public PlanRepository(MyContextClass context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Plan>> GetAllPlansAsync(Expression<Func<Plan, bool>>? predicate, CancellationToken ct = default)
        {
            return predicate is null ?
                await _context.Plans.AsNoTracking().ToListAsync(ct)
                : await _context.Plans.AsNoTracking().Where(predicate).ToListAsync(ct);
        }

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await _context.Plans.FindAsync([id], ct);
        }

        public async Task<int> UpdatePlanAsync(CancellationToken ct = default)
        {

            try
            {
                var res = await _context.SaveChangesAsync(ct);
                return res;
            }
            catch(DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
