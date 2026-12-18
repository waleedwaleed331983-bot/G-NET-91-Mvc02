using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly MyContextClass _context;
        public PlanRepository(MyContextClass context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Plans>> GetAllPlansAsync(CancellationToken ct = default)
        {
            return await _context.Plans.ToListAsync(ct);
        }

        public async Task<Plans?> GetPlanByIdAsync(int id, CancellationToken ct = default)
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
