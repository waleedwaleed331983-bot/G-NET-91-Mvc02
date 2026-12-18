using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class MemberShipRepository : IMemberShipRepository
    {
        private readonly MyContextClass myContextClass;

        public MemberShipRepository(MyContextClass myContextClass)
        {
            this.myContextClass = myContextClass;
        }
        public async Task<bool> AnyAsync(Expression<Func<MemberShips, bool>> expression, CancellationToken ct = default)
        {
            return await myContextClass.MemberShips.AnyAsync(expression, ct);

        }
    }
}
